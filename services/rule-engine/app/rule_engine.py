from typing import Dict, Any, List
import logging

logger = logging.getLogger(__name__)


class RuleEngine:
    def __init__(self):
        self.rules: Dict[str, Dict[str, Any]] = {
            "condition-evaluator": {
                "type": "condition",
                "description": "Evaluates a condition expression"
            },
            "default-approval": {
                "type": "decision",
                "description": "Default approval rule",
                "logic": lambda vars, ctx: {"result": True, "outputVariables": {"approved": True}}
            }
        }

    async def execute_rule(
        self,
        rule_id: str,
        context: Dict[str, Any],
        variables: Dict[str, Any]
    ) -> Dict[str, Any]:
        """
        Execute a rule based on rule_id, context, and variables.
        Returns a dictionary with 'result' and 'outputVariables'.
        """
        logger.info(f"Executing rule {rule_id} with context {context} and variables {variables}")

        # Handle condition evaluator
        if rule_id == "condition-evaluator":
            return self._evaluate_condition(context, variables)

        # Handle specific rule
        rule = self.rules.get(rule_id)
        if not rule:
            # Default rule execution - simple pass-through
            return {
                "result": True,
                "outputVariables": variables.copy()
            }

        # Execute rule logic
        if "logic" in rule and callable(rule["logic"]):
            return rule["logic"](variables, context)

        # Default: return variables as-is
        return {
            "result": True,
            "outputVariables": variables.copy()
        }

    def _evaluate_condition(
        self,
        context: Dict[str, Any],
        variables: Dict[str, Any]
    ) -> Dict[str, Any]:
        """
        Evaluate a condition expression.
        Supports simple Python-like expressions.
        """
        condition = context.get("condition", "")
        if not condition:
            return {
                "result": True,
                "outputVariables": {}
            }

        try:
            # Simple condition evaluation
            # In production, use a proper expression evaluator like simpleeval
            # For now, support basic comparisons
            result = self._safe_eval(condition, variables)
            return {
                "result": bool(result),
                "outputVariables": {}
            }
        except Exception as e:
            logger.error(f"Error evaluating condition: {e}")
            return {
                "result": False,
                "outputVariables": {}
            }

    def _safe_eval(self, expression: str, variables: Dict[str, Any]) -> Any:
        """
        Safely evaluate a simple expression.
        WARNING: In production, use a proper expression evaluator library.
        """
        # Replace variable references with their values
        for key, value in variables.items():
            expression = expression.replace(key, str(value))

        # Evaluate simple comparisons
        if "==" in expression:
            parts = expression.split("==")
            if len(parts) == 2:
                return parts[0].strip() == parts[1].strip()
        elif "!=" in expression:
            parts = expression.split("!=")
            if len(parts) == 2:
                return parts[0].strip() != parts[1].strip()
        elif ">" in expression:
            parts = expression.split(">")
            if len(parts) == 2:
                try:
                    return float(parts[0].strip()) > float(parts[1].strip())
                except ValueError:
                    return parts[0].strip() > parts[1].strip()
        elif "<" in expression:
            parts = expression.split("<")
            if len(parts) == 2:
                try:
                    return float(parts[0].strip()) < float(parts[1].strip())
                except ValueError:
                    return parts[0].strip() < parts[1].strip()
        elif ">=" in expression:
            parts = expression.split(">=")
            if len(parts) == 2:
                try:
                    return float(parts[0].strip()) >= float(parts[1].strip())
                except ValueError:
                    return parts[0].strip() >= parts[1].strip()
        elif "<=" in expression:
            parts = expression.split("<=")
            if len(parts) == 2:
                try:
                    return float(parts[0].strip()) <= float(parts[1].strip())
                except ValueError:
                    return parts[0].strip() <= parts[1].strip()

        # Default: try to evaluate as boolean
        expression_lower = expression.lower().strip()
        if expression_lower in ("true", "1", "yes"):
            return True
        elif expression_lower in ("false", "0", "no"):
            return False

        return bool(expression)

    def list_rules(self) -> List[Dict[str, Any]]:
        """List all available rules."""
        return [
            {"id": rule_id, **rule_info}
            for rule_id, rule_info in self.rules.items()
        ]

