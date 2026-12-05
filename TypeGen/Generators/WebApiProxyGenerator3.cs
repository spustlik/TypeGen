using System.Collections.Generic;
using TypeGen;
using TypeGen.Generators.WebApi;

namespace TypeGen.Generators
{
    //TODO: in webapireflection better support for routes atts on class+method
    //[Route("api/[controller]")]
    //& get route name from method if not set

    public class WebApiProxyGenerator3 : WebApiProxyGenerator2
    {
        public WebApiProxyGenerator3(ReflectionGeneratorBase reflectionGenerator) : base(reflectionGenerator)
        {
        }

        protected override string GetActionFnName(ActionModel action)
        {
            var n = action.Name;
            const string ASYNC = "Async";
            if (n.EndsWith(ASYNC))
                n = n.Substring(0, n.Length - ASYNC.Length);
            return n+"_call";
        }

        protected override void SetActionFnResultType(ActionModel action, FunctionMember fn)
        {
            //no
        }
        protected override IEnumerable<RawStatementBase> GetActionFnCallStatements(ActionModel action)
        {
            var name = $"this._build{action.HttpMethod.ToUpper()}";
            if (action.ResultType != null)
                yield return new TypescriptTypeReference(name) { GenericParameters = { _reflectionGenerator.GenerateFromType(action.ResultType) } };
            else
                yield return new TypescriptTypeReference(name) { GenericParameters = { PrimitiveType.Void } };
        }
    }
}