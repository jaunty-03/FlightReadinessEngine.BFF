/**
 * Sample React Component for Flight Readiness Dashboard
 * 
 * This component demonstrates how to integrate with the BFF API
 * and display flight readiness information in a React application.
 */

import React, { useState } from 'react';

// TypeScript interfaces matching BFF response models
interface ReadinessQueryResponse {
  success: boolean;
  intent: string;
  query: string;
  extractedFlightIds: string[];
  targetEndpoint: string;
  data: any;
  error?: ErrorDetails;
  timestamp: string;
}

interface ErrorDetails {
  code: string;
  message: string;
  detail?: string;
}

interface MasterFlightSupervisorResponse {
  flightId: string;
  finalDispatchDecision: string;
  criticalRiskSynthesis: string;
  domainClearanceChecklist: {
    crewClearance: string;
    fuelClearance: string;
    planningClearance: string;
    groundClearance: string;
  };
  masterActionItems: string[];
}

const FlightReadinessDashboard: React.FC = () => {
  const [query, setQuery] = useState('');
  const [loading, setLoading] = useState(false);
  const [response, setResponse] = useState<ReadinessQueryResponse | null>(null);

  const BFF_API_URL = 'http://localhost:5042/api/readiness';

  const handleQuerySubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!query.trim()) {
      alert('Please enter a query');
      return;
    }

    setLoading(true);
    setResponse(null);

    try {
      const res = await fetch(`${BFF_API_URL}/query`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ userQuery: query })
      });

      const data: ReadinessQueryResponse = await res.json();
      setResponse(data);
    } catch (error) {
      console.error('Error calling BFF API:', error);
      setResponse({
        success: false,
        intent: 'error',
        query,
        extractedFlightIds: [],
        targetEndpoint: '',
        data: null,
        error: {
          code: 'NETWORK_ERROR',
          message: 'Failed to connect to BFF API',
          detail: String(error)
        },
        timestamp: new Date().toISOString()
      });
    } finally {
      setLoading(false);
    }
  };

  const renderComprehensiveReadiness = (data: MasterFlightSupervisorResponse) => {
    const isApproved = data.finalDispatchDecision === 'APPROVED_FOR_DEPARTURE';
    
    return (
      <div className={`readiness-card ${isApproved ? 'approved' : 'grounded'}`}>
        <div className="flight-header">
          <h2>Flight {data.flightId}</h2>
          <span className={`dispatch-badge ${isApproved ? 'success' : 'danger'}`}>
            {data.finalDispatchDecision}
          </span>
        </div>

        <div className="risk-synthesis">
          <h3>Risk Analysis</h3>
          <p>{data.criticalRiskSynthesis}</p>
        </div>

        <div className="clearance-checklist">
          <h3>Domain Clearances</h3>
          <div className="checklist-grid">
            <ClearanceItem 
              domain="Crew" 
              status={data.domainClearanceChecklist.crewClearance} 
            />
            <ClearanceItem 
              domain="Fuel" 
              status={data.domainClearanceChecklist.fuelClearance} 
            />
            <ClearanceItem 
              domain="Planning" 
              status={data.domainClearanceChecklist.planningClearance} 
            />
            <ClearanceItem 
              domain="Ground" 
              status={data.domainClearanceChecklist.groundClearance} 
            />
          </div>
        </div>

        {data.masterActionItems.length > 0 && (
          <div className="action-items">
            <h3>Action Items</h3>
            <ul>
              {data.masterActionItems.map((item, idx) => (
                <li key={idx}>{item}</li>
              ))}
            </ul>
          </div>
        )}
      </div>
    );
  };

  const renderDomainReadiness = (data: any) => {
    const isCleared = data.clearanceStatus === 'CLEARED';
    
    return (
      <div className={`domain-card ${isCleared ? 'cleared' : 'hold'}`}>
        <div className="domain-header">
          <h2>Flight {data.flightId}</h2>
          <span className="domain-badge">{data.agentDomain}</span>
          <span className={`status-badge ${isCleared ? 'success' : 'warning'}`}>
            {data.clearanceStatus}
          </span>
        </div>

        <div className="risk-summary">
          <h3>Risk Summary</h3>
          <p>{data.domainRiskSummary || data.riskAssessmentSummary}</p>
        </div>

        {data.mitigationSteps && data.mitigationSteps.length > 0 && (
          <div className="mitigation-steps">
            <h3>Mitigation Steps</h3>
            <ul>
              {data.mitigationSteps.map((step: string, idx: number) => (
                <li key={idx}>{step}</li>
              ))}
            </ul>
          </div>
        )}
      </div>
    );
  };

  const renderResponseData = () => {
    if (!response || !response.data) return null;

    // Comprehensive readiness response
    if (response.intent === 'comprehensive_readiness') {
      return renderComprehensiveReadiness(response.data);
    }

    // Domain-specific responses
    if (response.data.agentDomain || response.data.clearanceStatus) {
      return renderDomainReadiness(response.data);
    }

    // Multiple flights response
    if (response.data.flights && Array.isArray(response.data.flights)) {
      return (
        <div className="multi-flight-container">
          {response.data.flights.map((flight: any, idx: number) => (
            <div key={idx}>
              {renderDomainReadiness(flight)}
            </div>
          ))}
        </div>
      );
    }

    // Generic JSON display
    return (
      <div className="generic-response">
        <pre>{JSON.stringify(response.data, null, 2)}</pre>
      </div>
    );
  };

  return (
    <div className="flight-readiness-dashboard">
      <header>
        <h1>Flight Readiness Dashboard</h1>
      </header>

      <div className="query-section">
        <form onSubmit={handleQuerySubmit}>
          <div className="input-group">
            <input
              type="text"
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              placeholder="Ask about flight readiness... (e.g., 'Is flight AA-123 ready?')"
              className="query-input"
              disabled={loading}
            />
            <button 
              type="submit" 
              disabled={loading}
              className="submit-button"
            >
              {loading ? 'Checking...' : 'Check Readiness'}
            </button>
          </div>
        </form>

        <div className="example-queries">
          <p>Example queries:</p>
          <button onClick={() => setQuery("Is flight AA-123 ready?")}>
            Comprehensive Readiness
          </button>
          <button onClick={() => setQuery("Check crew status for AI-101")}>
            Crew Status
          </button>
          <button onClick={() => setQuery("Maintenance check for FL-456")}>
            Maintenance
          </button>
        </div>
      </div>

      {loading && (
        <div className="loading-spinner">
          <p>Analyzing flight readiness...</p>
        </div>
      )}

      {response && !loading && (
        <div className="response-section">
          <div className="response-metadata">
            <span>Intent: <strong>{response.intent}</strong></span>
            <span>Flight IDs: <strong>{response.extractedFlightIds.join(', ')}</strong></span>
            <span>Timestamp: {new Date(response.timestamp).toLocaleString()}</span>
          </div>

          {response.success ? (
            renderResponseData()
          ) : (
            <div className="error-message">
              <h3>Error: {response.error?.code}</h3>
              <p>{response.error?.message}</p>
              {response.error?.detail && <small>{response.error.detail}</small>}
            </div>
          )}
        </div>
      )}
    </div>
  );
};

// Helper component for clearance items
const ClearanceItem: React.FC<{ domain: string; status: string }> = ({ domain, status }) => {
  const isCleared = status === 'CLEARED';
  
  return (
    <div className={`clearance-item ${isCleared ? 'cleared' : 'not-cleared'}`}>
      <span className="domain-name">{domain}</span>
      <span className={`status ${isCleared ? 'success' : 'warning'}`}>
        {isCleared ? '✓' : '⚠'} {status}
      </span>
    </div>
  );
};

export default FlightReadinessDashboard;


/* 
 * Sample CSS Styles 
 * Add this to your styles file
 */

/*
.flight-readiness-dashboard {
  max-width: 1200px;
  margin: 0 auto;
  padding: 20px;
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
}

header {
  text-align: center;
  margin-bottom: 30px;
}

.query-section {
  background: #f5f5f5;
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 30px;
}

.input-group {
  display: flex;
  gap: 10px;
  margin-bottom: 15px;
}

.query-input {
  flex: 1;
  padding: 12px;
  border: 2px solid #ddd;
  border-radius: 4px;
  font-size: 16px;
}

.submit-button {
  padding: 12px 30px;
  background: #007bff;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 16px;
}

.submit-button:disabled {
  background: #ccc;
  cursor: not-allowed;
}

.example-queries {
  display: flex;
  gap: 10px;
  align-items: center;
  flex-wrap: wrap;
}

.example-queries button {
  padding: 8px 16px;
  background: white;
  border: 1px solid #ddd;
  border-radius: 4px;
  cursor: pointer;
}

.readiness-card, .domain-card {
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  margin-bottom: 20px;
}

.readiness-card.approved {
  border-left: 4px solid #28a745;
}

.readiness-card.grounded {
  border-left: 4px solid #dc3545;
}

.flight-header, .domain-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.dispatch-badge, .status-badge {
  padding: 8px 16px;
  border-radius: 4px;
  font-weight: bold;
}

.dispatch-badge.success, .status-badge.success {
  background: #28a745;
  color: white;
}

.dispatch-badge.danger, .status-badge.warning {
  background: #ffc107;
  color: black;
}

.checklist-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 15px;
}

.clearance-item {
  padding: 15px;
  background: #f8f9fa;
  border-radius: 4px;
  border: 2px solid transparent;
}

.clearance-item.cleared {
  border-color: #28a745;
}

.clearance-item.not-cleared {
  border-color: #ffc107;
}

.error-message {
  background: #f8d7da;
  color: #721c24;
  padding: 20px;
  border-radius: 4px;
  border-left: 4px solid #dc3545;
}

.loading-spinner {
  text-align: center;
  padding: 40px;
}
*/
