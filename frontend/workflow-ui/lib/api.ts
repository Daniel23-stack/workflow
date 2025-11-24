import axios from 'axios';

const API_BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL || 'http://localhost:5000';

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export interface WorkflowDefinition {
  id: string;
  name: string;
  version: string;
  description: string;
  createdAt: string;
  updatedAt?: string;
  createdBy: string;
  nodes: WorkflowNode[];
  edges: WorkflowEdge[];
}

export interface WorkflowNode {
  id: string;
  type: string;
  label: string;
  properties: Record<string, any>;
  position: { x: number; y: number };
}

export interface WorkflowEdge {
  id: string;
  sourceId: string;
  targetId: string;
  label?: string;
  condition?: string;
}

export interface WorkflowInstance {
  id: string;
  workflowDefinitionId: string;
  status: string;
  createdAt: string;
  startedAt?: string;
  completedAt?: string;
  startedBy?: string;
  variables: Record<string, any>;
  currentNodeId?: string;
  tasks: TaskInstance[];
}

export interface TaskInstance {
  id: string;
  workflowInstanceId: string;
  nodeId: string;
  status: string;
  createdAt: string;
  startedAt?: string;
  completedAt?: string;
  assignedTo?: string;
  inputData: Record<string, any>;
  outputData: Record<string, any>;
  errorMessage?: string;
}

export const workflowApi = {
  // Workflow Definitions
  getDefinitions: async (): Promise<WorkflowDefinition[]> => {
    const response = await apiClient.get('/api/workflowdefinitions');
    return response.data;
  },

  getDefinition: async (id: string): Promise<WorkflowDefinition> => {
    const response = await apiClient.get(`/api/workflowdefinitions/${id}`);
    return response.data;
  },

  createDefinition: async (data: {
    name: string;
    description: string;
    nodes: WorkflowNode[];
    edges: WorkflowEdge[];
  }): Promise<WorkflowDefinition> => {
    const response = await apiClient.post('/api/workflowdefinitions', data);
    return response.data;
  },

  updateDefinition: async (id: string, data: {
    name: string;
    description: string;
    nodes: WorkflowNode[];
    edges: WorkflowEdge[];
  }): Promise<WorkflowDefinition> => {
    const response = await apiClient.put(`/api/workflowdefinitions/${id}`, data);
    return response.data;
  },

  deleteDefinition: async (id: string): Promise<void> => {
    await apiClient.delete(`/api/workflowdefinitions/${id}`);
  },

  // Workflow Instances
  getInstances: async (workflowDefinitionId?: string): Promise<WorkflowInstance[]> => {
    const params = workflowDefinitionId ? { workflowDefinitionId } : {};
    const response = await apiClient.get('/api/workflowinstances', { params });
    return response.data;
  },

  getInstance: async (id: string): Promise<WorkflowInstance> => {
    const response = await apiClient.get(`/api/workflowinstances/${id}`);
    return response.data;
  },

  createInstance: async (data: {
    workflowDefinitionId: string;
    variables: Record<string, any>;
  }): Promise<WorkflowInstance> => {
    const response = await apiClient.post('/api/workflowinstances', data);
    return response.data;
  },

  startInstance: async (id: string): Promise<WorkflowInstance> => {
    const response = await apiClient.post(`/api/workflowinstances/${id}/start`);
    return response.data;
  },

  executeNextStep: async (id: string): Promise<WorkflowInstance> => {
    const response = await apiClient.post(`/api/workflowinstances/${id}/execute`);
    return response.data;
  },
};

