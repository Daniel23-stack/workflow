'use client';

import { useEffect, useState } from 'react';
import { workflowApi, WorkflowDefinition, WorkflowInstance } from '@/lib/api';
import Link from 'next/link';

export default function WorkflowsPage() {
  const [definitions, setDefinitions] = useState<WorkflowDefinition[]>([]);
  const [instances, setInstances] = useState<WorkflowInstance[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [defs, insts] = await Promise.all([
        workflowApi.getDefinitions(),
        workflowApi.getInstances(),
      ]);
      setDefinitions(defs);
      setInstances(insts);
    } catch (error) {
      console.error('Error loading workflows:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleStartInstance = async (definitionId: string) => {
    try {
      const instance = await workflowApi.createInstance({
        workflowDefinitionId: definitionId,
        variables: {},
      });
      await workflowApi.startInstance(instance.id);
      loadData();
    } catch (error) {
      console.error('Error starting instance:', error);
      alert('Failed to start workflow instance');
    }
  };

  if (loading) {
    return <div className="p-8">Loading...</div>;
  }

  return (
    <div className="p-8">
      <div className="flex justify-between items-center mb-8">
        <h1 className="text-4xl font-bold">Workflows</h1>
        <Link
          href="/designer"
          className="px-6 py-2 bg-blue-600 text-white rounded hover:bg-blue-700"
        >
          Create New Workflow
        </Link>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
        <div>
          <h2 className="text-2xl font-semibold mb-4">Workflow Definitions</h2>
          <div className="space-y-4">
            {definitions.length === 0 ? (
              <p className="text-gray-500">No workflow definitions found</p>
            ) : (
              definitions.map((def) => (
                <div
                  key={def.id}
                  className="p-4 border rounded-lg hover:bg-gray-50 dark:hover:bg-gray-800"
                >
                  <h3 className="font-semibold text-lg">{def.name}</h3>
                  <p className="text-sm text-gray-600 dark:text-gray-400">
                    {def.description}
                  </p>
                  <div className="mt-2 flex gap-2">
                    <button
                      onClick={() => handleStartInstance(def.id)}
                      className="px-4 py-1 bg-green-600 text-white text-sm rounded hover:bg-green-700"
                    >
                      Start Instance
                    </button>
                    <Link
                      href={`/workflows/${def.id}`}
                      className="px-4 py-1 bg-blue-600 text-white text-sm rounded hover:bg-blue-700"
                    >
                      View Details
                    </Link>
                  </div>
                </div>
              ))
            )}
          </div>
        </div>

        <div>
          <h2 className="text-2xl font-semibold mb-4">Workflow Instances</h2>
          <div className="space-y-4">
            {instances.length === 0 ? (
              <p className="text-gray-500">No workflow instances found</p>
            ) : (
              instances.map((instance) => (
                <div
                  key={instance.id}
                  className="p-4 border rounded-lg hover:bg-gray-50 dark:hover:bg-gray-800"
                >
                  <div className="flex justify-between items-start">
                    <div>
                      <h3 className="font-semibold">Instance {instance.id.slice(0, 8)}</h3>
                      <p className="text-sm text-gray-600 dark:text-gray-400">
                        Status: <span className="font-medium">{instance.status}</span>
                      </p>
                      {instance.currentNodeId && (
                        <p className="text-xs text-gray-500">
                          Current Node: {instance.currentNodeId}
                        </p>
                      )}
                    </div>
                    <span
                      className={`px-2 py-1 text-xs rounded ${
                        instance.status === 'Completed'
                          ? 'bg-green-100 text-green-800'
                          : instance.status === 'Failed'
                          ? 'bg-red-100 text-red-800'
                          : 'bg-yellow-100 text-yellow-800'
                      }`}
                    >
                      {instance.status}
                    </span>
                  </div>
                  <Link
                    href={`/workflows/instances/${instance.id}`}
                    className="mt-2 inline-block text-sm text-blue-600 hover:underline"
                  >
                    View Details →
                  </Link>
                </div>
              ))
            )}
          </div>
        </div>
      </div>
    </div>
  );
}

