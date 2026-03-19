// Minimal Fusion RPC test — proves WebSocket connection works.
// PoC experiment only.

import { useState, useEffect } from "react";
import { useFusion } from "../lib/fusion-context";

export function FusionTestPage() {
  const { carService, peer } = useFusion();
  const [result, setResult] = useState<string>("Not tested yet");
  const [loading, setLoading] = useState(false);
  const [connState, setConnState] = useState("unknown");

  useEffect(() => {
    const checkState = () => {
      const kind = (peer as any)._connectionKind;
      const states = ["Disconnected", "Connecting", "Connected"];
      setConnState(states[kind] ?? `unknown(${kind})`);
    };
    checkState();
    peer.connected.add(checkState);
    peer.disconnected.add(checkState);
    const interval = setInterval(checkState, 1000);
    return () => {
      clearInterval(interval);
      peer.connected.remove(checkState);
      peer.disconnected.remove(checkState);
    };
  }, [peer]);

  async function testGetAll() {
    setLoading(true);
    setResult("Calling carService.GetAll over WebSocket RPC...");
    try {
      const data = await carService.GetAll({ page: 0, pageSize: 5 });
      setResult("SUCCESS:\n" + JSON.stringify(data, null, 2));
    } catch (err) {
      setResult("ERROR:\n" + (err instanceof Error ? err.message + "\n" + err.stack : String(err)));
    } finally {
      setLoading(false);
    }
  }

  async function testGet() {
    setLoading(true);
    setResult("Calling carService.Get(1) over WebSocket RPC...");
    try {
      const data = await carService.Get(1);
      setResult("SUCCESS:\n" + JSON.stringify(data, null, 2));
    } catch (err) {
      setResult("ERROR:\n" + (err instanceof Error ? err.message + "\n" + err.stack : String(err)));
    } finally {
      setLoading(false);
    }
  }

  return (
    <div>
      <h2>Fusion RPC Test</h2>
      <p>Tests direct WebSocket/RPC calls to .NET Fusion ICarService (no REST).</p>
      <p><strong>Connection state:</strong> {connState} | <strong>isConnected:</strong> {String(peer.isConnected)}</p>
      <div style={{ display: "flex", gap: 8, marginBottom: 16 }}>
        <button onClick={testGetAll} disabled={loading}>Test GetAll</button>
        <button onClick={testGet} disabled={loading}>Test Get(1)</button>
      </div>
      <pre style={{ background: "#f5f5f5", padding: 16, whiteSpace: "pre-wrap", maxHeight: 400, overflow: "auto" }}>
        {result}
      </pre>
    </div>
  );
}
