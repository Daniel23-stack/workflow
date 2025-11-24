'use client';

import { useEffect, useState } from 'react';
import { useParams } from 'next/navigation';
import { workflowApi, WorkflowInstance } from '@/lib/api';
import Link from 'next/link';

export default function WorkflowInstancePage() {
  const params = useParams();
  const id = params.id as string;
  const [instance, setInstance] = useState<WorkflowInstance | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (id) {
      loadInstance();
      // Poll for updates
      const interval = setInterval(loadInstance, 2000);
      return () => clearInterval(interval);
    }
  }, [id]);

  const loadInstance = async () => {
    try {
      const inst = await workflowApi.getInstance(id);
      setInstance(inst);
    } catch (error) {
      console.error('Error loading workflow instance:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleExecuteNext = async () => {
    if (!instance) return;
    try {
      const updated = await workflowApi.executeNextStep(instance.id);
      setInstance(updated);
    } catch (error) {
      console.error('Error executing next step:', error);
      alert('Failed to execute next step');
    }
  };

  if (loading) {
    return <div className="p-8">Loading...</div>;
  }

  if (!instance) {
    return <div className="p-8">Workflow instance not found</div>;
  }

  return (
    <div className="p-8">
      <Link href="/workflows" className="text-blue-600 hover:underline mb-4 inline-block">
        ← Back to Workflows
      </Link>
      <div className="flex justify-between items-start mb-4">
        <div>
          <h1 className="text-4xl font-bold">Workflow Instance</h1>
          <p className="text-gray-600 dark:text-gray-400">ID: {instance.id}</p>
        </div>
        <div className="flex gap-2">
          {instance.status === 'Running' && (
            <button
              onClick={handleExecuteNext}
              className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700"
            >
              Execute Next Step
            </button>
          )}
          <span
            className={`px-4 py-2 rounded font-semibold ${
              instance.status === 'Completed'
                ? 'bg-green-100 text-green-800'
                : instance.status === 'Failed'
                ? 'bg-red-100 text-red-800'
                : instance.status === 'Running'
                ? 'bg-blue-100 text-blue-800'
                : 'bg-gray-100 text-gray-800'
            }`}
          >
            {instance.status}
          </span>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
        <div>
          <h2 className="text-2xl font-semibold mb-4">Details</h2>
          <div className="space-y-2">
            <div>
              <span className="font-semibold">Created:</span>{' '}
              {new Date(instance.createdAt).toLocaleString()}
            </div>
            {instance.startedAt && (
              <div>
                <span className="font-semibold">Started:</span>{' '}
                {new Date(instance.startedAt).toLocaleString()}
              </div>
            )}
            {instance.completedAt && (
              <div>
                <span className="font-semibold">Completed:</span>{' '}
                {new Date(instance.completedAt).toLocaleString()}
              </div>
            )}
            {instance.currentNodeId && (
              <div>
                <span className="font-semibold">Current Node:</span> {instance.currentNodeId}
              </div>
            )}
          </div>
        </div>

        <div>
          <h2 className="text-2xl font-semibold mb-4">Variables</h2>
          <div className="bg-gray-100 dark:bg-gray-800 p-4 rounded">
            <pre className="text-sm overflow-auto">
              {JSON.stringify(instance.variables, null, 2)}
            </pre>
          </div>
        </div>
      </div>

      {instance.tasks.length > 0 && (
        <div className="mt-8">
          <h2 className="text-2xl font-semibold mb-4">Tasks</h2>
          <div className="space-y-2">
            {instance.tasks.map((task) => (
              <div key={task.id} className="p-4 border rounded">
                <div className="flex justify-between items-start">
                  <div>
                    <div className="font-semibold">Task {task.id.slice(0, 8)}</div>
                    <div className="text-sm text-gray-600 dark:text-gray-400">
                      Node: {task.nodeId} | Status: {task.status}
                    </div>
                  </div>
                  <span
                    className={`px-2 py-1 text-xs rounded ${
                      task.status === 'Completed'
                        ? 'bg-green-100 text-green-800'
                        : task.status === 'Failed'
                        ? 'bg-red-100 text-red-800'
                        : 'bg-yellow-100 text-yellow-800'
                    }`}
                  >
                    {task.status}
                  </span>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}

