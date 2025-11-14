namespace WebApi.PL.Middleware
{
    public class ExceptionHandler
    {
        private readonly RequestDelegate nextFunc;
        public ExceptionHandler(RequestDelegate nextFunc)
        {
            this.nextFunc = nextFunc;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try {
                await nextFunc(context);
            }catch(Exception e)
            {
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync(e.Message);
            }
        }


    }
}
