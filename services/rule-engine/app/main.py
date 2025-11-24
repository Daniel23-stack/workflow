from fastapi import FastAPI, HTTPException, Depends
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
from typing import Dict, Any, Optional
import os
from app.rule_engine import RuleEngine
from app.auth import verify_token

app = FastAPI(title="Rule Engine API", version="1.0.0")

# CORS configuration
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],  # In production, specify exact origins
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

rule_engine = RuleEngine()


class ExecuteRuleRequest(BaseModel):
    ruleId: str
    context: Dict[str, Any] = {}
    variables: Dict[str, Any] = {}


class ExecuteRuleResponse(BaseModel):
    success: bool
    result: Optional[Any] = None
    errorMessage: Optional[str] = None
    outputVariables: Dict[str, Any] = {}


@app.get("/health")
async def health_check():
    return {"status": "healthy"}


@app.post("/api/rules/execute", response_model=ExecuteRuleResponse)
async def execute_rule(
    request: ExecuteRuleRequest,
    # token: str = Depends(verify_token)  # Uncomment when Keycloak is configured
):
    try:
        result = await rule_engine.execute_rule(
            rule_id=request.ruleId,
            context=request.context,
            variables=request.variables
        )
        
        return ExecuteRuleResponse(
            success=True,
            result=result.get("result"),
            outputVariables=result.get("outputVariables", {})
        )
    except Exception as e:
        return ExecuteRuleResponse(
            success=False,
            errorMessage=str(e)
        )


@app.get("/api/rules")
async def list_rules():
    return {
        "rules": rule_engine.list_rules()
    }


if __name__ == "__main__":
    import uvicorn
    uvicorn.run(app, host="0.0.0.0", port=8000)

