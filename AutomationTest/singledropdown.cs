using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class singledropdown
    {
        [Test]
        public async Task dpdown()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://www.hyrtutorials.com/p/html-dropdown-elements-practice.html");
            // await page.SelectOptionAsync("#course", new SelectOptionValue { Label = "Java" });  //using label
            //await page.SelectOptionAsync("#course", new SelectOptionValue { Index = 3 });   //using index
            await page.SelectOptionAsync("#course", new SelectOptionValue { Value = "java" });  //using value
            await page.WaitForTimeoutAsync(4000);


        }
    }
}
