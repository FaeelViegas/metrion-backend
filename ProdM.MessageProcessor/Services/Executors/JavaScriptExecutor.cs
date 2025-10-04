using Microsoft.ClearScript.V8;

namespace ProdM.MessageProcessor.Services.Executors;

public class JavaScriptExecutor
{
    public string ExecuteScript(string script, string payloadStr)
    {
        var engine = new V8ScriptEngine();

        engine.Execute(@"
            function atob(input) {
                var chars = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=';
                var str = String(input).replace(/=+$/, '');
                var output = '';

                if (str.length % 4 === 1) {
                    throw new Error('Invalid base64 string');
                }

                for (var bc = 0, bs, buffer, idx = 0; buffer = str.charAt(idx++); ~buffer && (bs = bc % 4 ? bs * 64 + buffer : buffer,
                    bc++ % 4) ? output += String.fromCharCode(255 & bs >> (-2 * bc & 6)) : 0) {
                    buffer = chars.indexOf(buffer);
                }

                return output;
            }
            ");

        engine.Script.payload = payloadStr;
        var result = engine.Evaluate(script) as string;

        return result;
    }
}