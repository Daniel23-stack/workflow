'use client';

import { useEffect, useState } from 'react';
import { useParams } from 'next/navigation';
import { workflowApi, WorkflowDefinition } from '@/lib/api';
import Link from 'next/link';

export default function WorkflowDefinitionPage() {
  const params = useParams();
  const id = params.id as string;
  const [definition, setDefinition] = useState<WorkflowDefinition | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (id) {
      loadDefinition();
    }
  }, [id]);

  const loadDefinition = async () => {
    try {
      const def = await workflowApi.getDefinition(id);
      setDefinition(def);
    } catch (error) {
      console.error('Error loading workflow definition:', error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return <div className="p-8">Loading...</div>;
  }

  if (!definition) {
    return <div className="p-8">Workflow definition not found</div>;
  }

  return (
    <div className="p-8">
      <Link href="/workflows" className="text-blue-600 hover:underline mb-4 inline-block">
        ← Back to Workflows
      </Link>
      <h1 className="text-4xl font-bold mb-4">{definition.name}</h1>
      <p className="text-gray-600 dark:text-gray-400 mb-8">{definition.description}</p>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
        <div>
          <h2 className="text-2xl font-semibold mb-4">Nodes</h2>
          <div className="space-y-2">
            {definition.nodes.map((node) => (
              <div key={node.id} className="p-3 border rounded">
                <div className="font-semibold">{node.label}</div>
                <div className="text-sm text-gray-600 dark:text-gray-400">
                  Type: {node.type} | ID: {node.id}
                </div>
              </div>
            ))}
          </div>
        </div>

        <div>
          <h2 className="text-2xl font-semibold mb-4">Edges</h2>
          <div className="space-y-2">
            {definition.edges.map((edge) => (
              <div key={edge.id} className="p-3 border rounded">
                <div className="font-semibold">
                  {edge.sourceId} → {edge.targetId}
                </div>
                {edge.label && (
                  <div className="text-sm text-gray-600 dark:text-gray-400">
                    Label: {edge.label}
                  </div>
                )}
                {edge.condition && (
                  <div className="text-sm text-gray-600 dark:text-gray-400">
                    Condition: {edge.condition}
                  </div>
                )}
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}

