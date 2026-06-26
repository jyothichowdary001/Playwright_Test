using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace Automation_Test.AutomationTest
{
    public class taskdropdown
    {
        [Test]
        public async Task dropdownautomation()
        {

            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await page.Locator("//input[@name='username']").FillAsync("Admin");
            await page.Locator("//input[@name='password']").FillAsync("admin123");
            await page.Locator("//button[@type='submit']").ClickAsync();
            await page.Locator("//span[contains(.,'Admin')]").ClickAsync();
            await page.Locator("//span[contains(.,'Organization ')]/parent::li").ClickAsync();

            var data = await page.Locator("//span[contains(.,'Organization ')]/parent::li").AllTextContentsAsync();
            await page.WaitForTimeoutAsync(4000);
        
            foreach (var item in data)
            {
                Console.WriteLine($"[(item)]");
                if (item.Contains("Locations"))
                {
                    await page.Locator("//a[contains(text(),'Locations')]").ClickAsync();
                    await page.Locator("(//input[@class='oxd-input oxd-input--active'])[2]").FillAsync("Jyothi");
                    await page.Locator("(//input[@class='oxd-input oxd-input--active'])[2]").InputValueAsync();



                }
                   
            }
            await page.WaitForTimeoutAsync(4000);
        }
    }
}
