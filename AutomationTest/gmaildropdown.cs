using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace Automation_Test.AutomationTest
{
    public class gmaildropdown
    {
        [Test]
        public async Task gmaildpdown()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://accounts.google.com/v3/signin/identifier?continue=https%3A%2F%2Fmail.google.com%2Fmail%2F&dsh=S-1908823969%3A1780553830970164&emr=1&ltmpl=default&ltmplcache=2&osid=1&passive=true&scc=1&service=mail&ss=1&flowName=GlifWebSignIn&flowEntry=ServiceLogin&ifkv=AWa2Pav_lA_r91djhYtb1yI0AaTLQXKkVyVNi9zlbGU-6LrRmQS8SOkKZXM-UshhBUp8SYO9HcJB");
            await page.Locator("//div[@class='VfPpkd-aPP78e']").ClickAsync();
             var value = await page.Locator("//div[@jsname='xl07Ob']").AllInnerTextsAsync();
            await page.WaitForTimeoutAsync(3000);

            foreach (var item in value)
            {
                Console.WriteLine($"[{item}]");
                await page.Locator("//li[@data-value='en-GB']").ClickAsync();
                await page.Locator("//input[@type='email']").FillAsync("Jyothi@gmail.com");
                await page.WaitForTimeoutAsync(2000);
                await browser.CloseAsync();
                // var count = await value.Count;
                /*var length = value.Count;

                for (int i = 0; i < length; i++)
                {
                    Console.WriteLine(length.nth(i).InnerTextAsync());
                }*/
            }
        }
    }
}
