import { Activity, ActivityTypes } from "@microsoft/agents-activity";
import { AgentApplication, MemoryStorage, TurnContext } from "@microsoft/agents-hosting";
import config from "./config";


// Define storage and application
const storage = new MemoryStorage();
export const agentApp = new AgentApplication({
  storage,
});


// Listen for ANY message to be received. MUST BE AFTER ANY OTHER MESSAGE HANDLERS
agentApp.onActivity(ActivityTypes.Message, async (context: TurnContext) => {
  // Echo back users request

  const typing = Activity.fromObject({ type: ActivityTypes.Typing });

   await context.sendActivity(typing);
  process.env["NODE_TLS_REJECT_UNAUTHORIZED"] = "0";
  
  const apiEndpoint = process.env["services__policyagent__http__0"];

  if (!apiEndpoint) {
    await context.sendActivity("API endpoint not configured.");
    return;
  }
  const url = `${apiEndpoint}/agent/chat?prompt=${encodeURIComponent(context.activity.text)}`;
  console.log(`Calling API: ${url}`);
  // Set up fetch timeout using AbortController
  const controller = new AbortController();
  const timeout = setTimeout(() => controller.abort(), 600000); // 10 minutes
  try {
    const response = await fetch(url, { method: "GET", signal: controller.signal });
    clearTimeout(timeout);
    if (!response.ok) {
      await context.sendActivity(`API error: ${response.statusText}`);
      return;
    }
    const answer = await response.text();
    await context.sendActivity(answer);
  } catch (err) {
    console.log(`Error calling API: ${err}`);
    await context.sendActivity(`API call failed: ${err}`);
  }
});
