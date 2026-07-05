namespace WebApplication1.Extensions
{
    public static class MiddlewareExtensions
    {
        public static WebApplication UseCustomMiddleware(this WebApplication app)
        {
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            return app;
        }
    }
}