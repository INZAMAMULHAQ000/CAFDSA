const { chromium } = require('playwright');

const TARGET_URL = 'http://localhost:5202';

(async () => {
  const browser = await chromium.launch({ headless: false, slowMo: 100 });
  const page = await browser.newPage();

  try {
    console.log('Navigating to login page...');
    await page.goto(`${TARGET_URL}/login`, { waitUntil: 'networkidle' });
    console.log('Login page loaded');

    // Login as admin
    console.log('Logging in as admin...');
    await page.fill('#username', 'admin');
    await page.fill('#password', 'Admin@123');
    await page.click('button.btn-login');
    
    await page.waitForTimeout(3000);
    console.log('Logged in successfully');

    // Try several work order IDs to find one with variations
    const testIds = [1, 2, 3, 4, 5, 10, 20, 50, 100];
    
    for (const id of testIds) {
      console.log(`\nTesting Work Order ID: ${id}`);
      await page.goto(`${TARGET_URL}/workorders/${id}`, { waitUntil: 'networkidle', timeout: 10000 });
      await page.waitForTimeout(2000);
      
      // Take screenshot
      await page.screenshot({ path: `c:/skills2/ccccvvv/CAFSD/tmp/wo-${id}.png`, fullPage: true });
      
      // Check page content
      const pageTitle = await page.title();
      console.log(`  Page Title: ${pageTitle}`);
      
      // Check for status
      try {
        const status = await page.locator('text=Status:').first().innerText();
        console.log(`  ${status}`);
      } catch (e) {
        console.log('  Could not find status');
      }
      
      // Check for variation section
      const hasVariations = await page.locator('text=Variation Work Orders').count();
      if (hasVariations > 0) {
        console.log('  ✓ HAS VARIATIONS!');
        
        // Count variation rows
        const rows = await page.locator('.variation-wo-table tbody tr').count();
        console.log(`  ✓ Found ${rows} variation(s)`);
        
        if (rows > 0) {
          console.log(`\n✅ FOUND: Work Order ${id} has variations!`);
          console.log(`   URL: ${TARGET_URL}/workorders/${id}`);
          
          // Take detailed screenshot
          await page.screenshot({ path: `c:/skills2/ccccvvv/CAFSD/tmp/wo-${id}-with-variations.png`, fullPage: true });
          console.log(`   Screenshot: c:/skills2/ccccvvv/CAFSD/tmp/wo-${id}-with-variations.png`);
          break;
        }
      } else {
        console.log('  No variations section');
      }
    }
    
    console.log('\n✅ Test complete! Check the screenshots in c:/skills2/ccccvvv/CAFSD/tmp/');

  } catch (error) {
    console.error('Error:', error.message);
    await page.screenshot({ path: 'c:/skills2/ccccvvv/CAFSD/tmp/error.png', fullPage: true });
  } finally {
    await browser.close();
  }
})();
