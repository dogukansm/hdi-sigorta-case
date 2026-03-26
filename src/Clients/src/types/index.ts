export interface IResult {
  success: boolean;
  message?: string;
}

export interface IDataResult<T> extends IResult {
  data: T;
}

export interface IPagedDataResult<T> extends IDataResult<T[]> {
  pageIndex: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface User {
  id: string;
  userName: string;
  email: string;
  firstName?: string;
  lastName?: string;
  fullName?: string;
  accessToken: string;
  refreshToken: string;
  tenantId?: string;
}

export interface Agreement {
  id: string;
  name: string;
  code: string;
  startDate: string;
  endDate: string;
  description?: string;
  riskThreshold: number;
  isRiskAnalysisRequired: boolean;
  marginalProfit: number;
  tenantId: string;
}

export interface Partner {
  id: string;
  name: string;
  code: string;
  contactEmail: string;
  apiKey: string;
  tenantId: string;
}

export interface BusinessTopic {
  id: string;
  title: string;
  content: string;
  calculatedRisk: number;
  agreementId: string;
  partnerId: string;
  isProcessed: boolean;
  createdAt: string;
}

export interface RiskAnalysis {
  id: string;
  businessTopicId: string;
  agreementId: string;
  riskScore: number;
  riskLevel: number;
  notes?: string;
}
