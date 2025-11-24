'use client';

import { useState, useCallback } from 'react';
import ReactFlow, {
  Node,
  Edge,
  addEdge,
  Connection,
  useNodesState,
  useEdgesState,
  Controls,
  Background,
  BackgroundVariant,
} from 'reactflow';
import 'reactflow/dist/style.css';
import { workflowApi, WorkflowNode, WorkflowEdge } from '@/lib/api';
import { useRouter } from 'next/navigation';

const nodeTypes = ['Start', 'Task', 'Decision', 'Gateway', 'End'];

export default function WorkflowDesigner() {
  const router = useRouter();
  const [nodes, setNodes, onNodesChange] = useNodesState([]);
  const [edges, setEdges, onEdgesChange] = useEdgesState([]);
  const [workflowName, setWorkflowName] = useState('');
  const [workflowDescription, setWorkflowDescription] = useState('');
  const [saving, setSaving] = useState(false);

  const onConnect = useCallback(
    (params: Connection) => setEdges((eds) => addEdge(params, eds)),
    [setEdges]
  );

  const addNode = useCallback((type: string) => {
    const newNode: Node = {
      id: `${type}-${Date.now()}`,
      type: 'default',
      position: { x: Math.random() * 400, y: Math.random() * 400 },
      data: { label: `${type} Node` },
    };
    setNodes((nds) => [...nds, newNode]);
  }, [setNodes]);

  const saveWorkflow = useCallback(async () => {
    if (!workflowName.trim()) {
      alert('Please enter a workflow name');
      return;
    }

    setSaving(true);
    try {
      const workflowNodes: WorkflowNode[] = nodes.map((node) => ({
        id: node.id,
        type: node.data.label?.split(' ')[0] || 'Task',
        label: node.data.label || node.id,
        properties: node.data.properties || {},
        position: node.position,
      }));

      const workflowEdges: WorkflowEdge[] = edges.map((edge) => ({
        id: edge.id,
        sourceId: edge.source,
        targetId: edge.target,
        label: edge.label,
        condition: edge.data?.condition,
      }));

      await workflowApi.createDefinition({
        name: workflowName,
        description: workflowDescription,
        nodes: workflowNodes,
        edges: workflowEdges,
      });

      router.push('/workflows');
    } catch (error) {
      console.error('Error saving workflow:', error);
      alert('Failed to save workflow');
    } finally {
      setSaving(false);
    }
  }, [workflowName, workflowDescription, nodes, edges, router]);

  return (
    <div className="h-screen flex flex-col">
      <div className="bg-gray-100 dark:bg-gray-800 p-4 border-b">
        <div className="flex items-center gap-4 mb-4">
          <input
            type="text"
            placeholder="Workflow Name"
            value={workflowName}
            onChange={(e) => setWorkflowName(e.target.value)}
            className="px-4 py-2 border rounded"
          />
          <input
            type="text"
            placeholder="Description"
            value={workflowDescription}
            onChange={(e) => setWorkflowDescription(e.target.value)}
            className="px-4 py-2 border rounded flex-1"
          />
          <button
            onClick={saveWorkflow}
            disabled={saving}
            className="px-6 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 disabled:opacity-50"
          >
            {saving ? 'Saving...' : 'Save Workflow'}
          </button>
        </div>
        <div className="flex gap-2">
          {nodeTypes.map((type) => (
            <button
              key={type}
              onClick={() => addNode(type)}
              className="px-4 py-2 bg-white dark:bg-gray-700 border rounded hover:bg-gray-50 dark:hover:bg-gray-600"
            >
              Add {type}
            </button>
          ))}
        </div>
      </div>
      <div className="flex-1">
        <ReactFlow
          nodes={nodes}
          edges={edges}
          onNodesChange={onNodesChange}
          onEdgesChange={onEdgesChange}
          onConnect={onConnect}
          fitView
        >
          <Background variant={BackgroundVariant.Dots} />
          <Controls />
        </ReactFlow>
      </div>
    </div>
  );
}

