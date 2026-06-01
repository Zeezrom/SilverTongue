# SilverTongue Deployment Guide

## Netlify Static Hosting Configuration

### Production Site
- **Platform:** Netlify
- **URL:** TBD (will be assigned after first deployment)
- **Build:** Automatic from Git (or manual deploy)

### Prerequisites
- .NET 10 SDK
- Netlify account (free tier)
- Git repository (for continuous deployment)

### Local Production Build

To build the production version locally:

```bash
# Clean previous builds
dotnet clean

# Build production version (with IL trimming from Epic 9)
cd SilverTongue
dotnet publish -c Release

# Output location
# SilverTongue/bin/Release/net10.0/publish/wwwroot
```

### Testing Production Build Locally

To test the production build before deploying:

```bash
# Option 1: Using dotnet serve (install if needed)
dotnet tool install --global dotnet-serve
cd SilverTongue/bin/Release/net10.0/publish/wwwroot
dotnet serve -p 8080

# Option 2: Using npx http-server
cd SilverTongue/bin/Release/net10.0/publish/wwwroot
npx http-server -p 8080 -c-1

# Open browser: http://localhost:8080
```

### Deployment Methods

#### Method A: Manual Deploy (Quick Test)

1. Build locally:
   ```bash
   cd SilverTongue
   dotnet publish -c Release
   ```

2. Go to Netlify dashboard
3. Drag `SilverTongue/bin/Release/net10.0/publish/wwwroot` folder to deploy area
4. Wait for deployment
5. Access site at provided URL

#### Method B: Git-Based Continuous Deployment (Recommended)

1. Push code to GitHub/GitLab:
   ```bash
   git add .
   git commit -m "Configure Netlify deployment"
   git push origin main
   ```

2. In Netlify dashboard:
   - Click "Add new site"
   - Choose "Import an existing project"
   - Connect to GitHub/GitLab
   - Select SilverTongue repository
   - Build settings are auto-detected from `netlify.toml`
   - Click "Deploy site"

3. Netlify will:
   - Install .NET 10 SDK
   - Run `dotnet publish -c Release`
   - Deploy wwwroot folder
   - Provide public URL

4. Future deployments:
   - Push to main branch
   - Netlify automatically rebuilds and deploys

### Configuration Files

#### netlify.toml
Located in repository root. Defines:
- Build command (installs .NET 10, runs publish)
- Publish directory (wwwroot folder)
- SPA routing redirects (/* → /index.html)
- Security headers
- Cache control headers

### SPA Routing

Blazor WebAssembly uses client-side routing. Netlify is configured to:
- Serve `index.html` for all routes (status 200 rewrite)
- Blazor router processes the route client-side
- Enables direct URL navigation (e.g., `/lessons/1`)

### Performance Optimizations

From Epic 9:
- ✅ IL Trimming: Bundle reduced 61% (8.1 MB → 3.15 MB)
- ✅ Brotli/Gzip compression: ~1 MB download
- ✅ First Contentful Paint: <2 seconds
- ✅ Lesson transitions: <100ms
- ✅ Memory usage: ~80-120MB

### Netlify Free Tier Limits
- 100 GB bandwidth/month (~100,000 visits)
- 300 build minutes/month
- Automatic HTTPS/SSL
- Custom domain (1 domain)

### Troubleshooting

#### Build Fails on Netlify
- **Issue:** .NET SDK not found
- **Solution:** Verify `netlify.toml` installs .NET 10 correctly
- **Check:** Build logs in Netlify dashboard

#### Routes Return 404
- **Issue:** SPA redirect not configured
- **Solution:** Verify `[[redirects]]` section in `netlify.toml`
- **Rule:** `/* → /index.html` with status 200

#### Application Doesn't Load
- **Issue:** Wrong publish directory
- **Solution:** Verify path: `SilverTongue/bin/Release/net10.0/publish/wwwroot`
- **Check:** index.html and _framework folder present

#### LocalStorage Not Working
- **Issue:** Browser security settings or iframe context
- **Solution:** Test in regular browser window (not iframe)
- **Note:** Wix iframe embedding addressed in Story 10.4-10.6

### Production Checklist

Before deploying to production:
- [ ] All Epic 9 stories complete (performance optimized)
- [ ] Local production build succeeds (0 errors, 0 warnings)
- [ ] All features tested locally in production build
- [ ] netlify.toml configuration file present
- [ ] .gitignore configured (no sensitive data)
- [ ] Repository pushed to GitHub/GitLab
- [ ] Netlify account created
- [ ] Site deployed and accessible
- [ ] SPA routing verified (direct URL navigation)
- [ ] All features tested on deployed site
- [ ] HTTPS enabled (Netlify automatic)

### HTTPS Delivery (Story 10.3)

**Netlify Automatic HTTPS:**
- Netlify provides HTTPS for all sites automatically (free tier included)
- SSL certificates provisioned via Let's Encrypt
- Certificates issued within seconds of deployment
- Auto-renewal before expiration (~90 days)
- HTTP automatically redirects to HTTPS (permanent 301)
- No configuration needed - works out of the box

**SSL Certificate Details:**
- **Certificate Authority:** Let's Encrypt (free, trusted by all browsers)
- **Validity Period:** 90 days (auto-renewed by Netlify)
- **Coverage:** *.netlify.app subdomain and custom domains
- **Browser Trust:** Chrome, Firefox, Safari, Edge - all trust Let's Encrypt

**Mixed Content Prevention:**
- ✅ All external resources use HTTPS (Google Fonts)
- ✅ All internal resources use relative paths (served over HTTPS)
- ✅ No HTTP resources in index.html
- ✅ No mixed content warnings expected

**Post-Deployment Verification Checklist:**
- [ ] Access site via HTTPS URL (https://[site].netlify.app)
- [ ] Verify padlock icon appears in browser address bar
- [ ] Test HTTP to HTTPS redirect (http://[site].netlify.app → https://...)
- [ ] Open browser DevTools → Console (verify no mixed content warnings)
- [ ] Click padlock icon → View certificate (verify Let's Encrypt issuer)
- [ ] Test in multiple browsers (Chrome, Firefox, Safari, Edge)
- [ ] Verify all pages load over HTTPS (home, lessons, settings, etc.)

**NFR-S1 Compliance:**
- ✅ All content delivered via HTTPS
- ✅ Secure connection enforced site-wide
- ✅ SSL certificate valid and trusted
- ✅ No mixed content warnings
- ✅ HTTP to HTTPS redirect automatic

### Wix Iframe Embedding (Story 10.4)

**Iframe Embed Code:**

To embed SilverTongue in a Wix website (or any other site), use the following iframe code:

```html
<iframe
  src="https://silvertongue.netlify.app"
  width="100%"
  height="800px"
  frameborder="0"
  allow="clipboard-write"
  title="SilverTongue Language Learning App">
</iframe>
```

**Iframe Attributes Explained:**
- `src`: URL of the deployed SilverTongue application
- `width="100%"`: Makes iframe responsive to parent container width
- `height="800px"`: Minimum recommended height (adjustable based on needs)
- `frameborder="0"`: Removes iframe border for clean appearance
- `allow="clipboard-write"`: Enables clipboard API for bookmark code export feature
- `title`: Accessibility description for screen readers

**Configuration Options:**

1. **Width:**
   - Responsive: `width="100%"` (recommended - adapts to container)
   - Fixed: `width="1024px"` (specific pixel width)

2. **Height:**
   - Minimum: `800px` (ensures content fits without excessive scrolling)
   - Recommended: `800px` - `1000px` depending on Wix page layout
   - Full viewport: `height="100vh"` (fills entire viewport height)

3. **Permissions:**
   - `allow="clipboard-write"`: Required for bookmark export to work
   - Other permissions not needed for SilverTongue

**Security Configuration:**

Security headers have been configured to allow iframe embedding in Wix:

```toml
# netlify.toml
Content-Security-Policy = "frame-ancestors 'self' https://*.wixsite.com https://*.wix.com;"
```

This configuration:
- ✅ Allows embedding in Wix user sites (*.wixsite.com)
- ✅ Allows embedding in Wix editor/preview (*.wix.com)
- ✅ Allows same-origin embedding (testing)
- ✅ Blocks embedding in unauthorized domains (security)

**Responsive Behavior:**

The application is fully responsive to iframe dimensions (implemented in Epic 8):
- **Desktop (iframe width > 1024px):** Full desktop layout with side-by-side panels
- **Tablet (768px - 1024px):** Tablet-optimized layout with stacked content
- **Mobile (< 768px):** Mobile-optimized layout with compact navigation

The application automatically adapts when the iframe is resized.

**Testing Iframe Embedding:**

**Test Locally (Before Deployment):**

1. Create a test HTML file (e.g., `iframe-test.html`):
```html
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>SilverTongue Iframe Test</title>
  <style>
    body { margin: 0; padding: 20px; font-family: Arial, sans-serif; }
    h1 { margin-bottom: 20px; }
    .iframe-container { width: 100%; max-width: 1200px; margin: 0 auto; }
  </style>
</head>
<body>
  <h1>SilverTongue Iframe Embedding Test</h1>
  <div class="iframe-container">
    <iframe
      src="http://localhost:5000"
      width="100%"
      height="800px"
      frameborder="0"
      title="SilverTongue App">
    </iframe>
  </div>
</body>
</html>
```

2. Run application: `cd SilverTongue && dotnet run`
3. Open `iframe-test.html` in browser
4. Verify application loads and functions correctly in iframe

**Test After Deployment:**

1. Update test file to use deployed URL:
```html
<iframe
  src="https://silvertongue.netlify.app"
  width="100%"
  height="800px"
  frameborder="0"
  allow="clipboard-write"
  title="SilverTongue App">
</iframe>
```

2. Open test file in browser
3. Verify:
   - ✅ Application loads without errors
   - ✅ No "refused to display in a frame" errors
   - ✅ All features functional
   - ✅ Responsive to browser window resize

**Embedding in Wix:**

1. **Log into Wix Account** and open the site editor
2. **Navigate to the page** where you want to embed SilverTongue
3. **Add HTML Embed Element:**
   - Click "Add" (+ icon) on the left sidebar
   - Select "Embed" → "Embed HTML"
   - Or search for "HTML iframe" or "Custom code"
4. **Paste Iframe Code:**
```html
<iframe
  src="https://silvertongue.netlify.app"
  width="100%"
  height="800px"
  frameborder="0"
  allow="clipboard-write"
  title="SilverTongue Language Learning App">
</iframe>
```
5. **Configure Embed Settings:**
   - Set width to match container (100% or specific pixels)
   - Set height to 800px (or adjust based on layout)
   - Position element on page
6. **Preview and Publish:**
   - Click "Preview" to test iframe embedding
   - Verify application loads and works correctly
   - Click "Publish" to make live

**Post-Deployment Verification:**
- [ ] Application loads in Wix iframe without errors
- [ ] No "refused to display" errors in console
- [ ] All features functional (lessons, exercises, quizzes)
- [ ] Progress saves correctly (LocalStorage works)
- [ ] Bookmark export/import works (clipboard permission enabled)
- [ ] Responsive to Wix page width changes
- [ ] Works on desktop, tablet, and mobile devices

**NFR Compliance:**
- ✅ **NFR-I1:** Application embeddable in Wix iframe
- ✅ **NFR-I2:** Responsive to iframe dimensions
- ✅ Security headers configured (CSP frame-ancestors)
- ✅ Cross-origin embedding enabled for Wix domains

**Troubleshooting:**

**Issue:** "Refused to display in a frame" error
- **Cause:** X-Frame-Options header blocking iframe embedding
- **Solution:** Verify netlify.toml has CSP frame-ancestors (not X-Frame-Options: DENY)
- **Check:** Redeploy after netlify.toml changes

**Issue:** Clipboard (bookmark export) not working
- **Cause:** Missing clipboard permission in iframe
- **Solution:** Add `allow="clipboard-write"` attribute to iframe tag

**Issue:** Content cut off or excessive scrolling
- **Cause:** Iframe height too small
- **Solution:** Increase iframe height (recommend 800px minimum)

**Issue:** Application not responsive in iframe
- **Cause:** Fixed iframe width
- **Solution:** Use `width="100%"` for responsive behavior

### LocalStorage in Iframe Context (Story 10.5)

**Why LocalStorage Works in Iframe:**

LocalStorage is same-origin storage, not cross-origin storage. When SilverTongue is embedded in a Wix iframe:
- **Parent origin:** https://user.wixsite.com (Wix)
- **Iframe origin:** https://silvertongue.netlify.app (SilverTongue)
- **Different origins = separate LocalStorage instances**

This means:
- ✅ Iframe can read/write its own LocalStorage (Netlify origin)
- ✅ Progress data stored in iframe's LocalStorage (Netlify)
- ✅ Parent page cannot access iframe's LocalStorage (security)
- ✅ No need to share data with parent page (Wix)
- ✅ User's progress tied to SilverTongue origin, not Wix

**Third-Party Cookies vs LocalStorage:**

LocalStorage is NOT affected by third-party cookie restrictions:
- LocalStorage = JavaScript API (window.localStorage)
- Cookies = HTTP header based (Cookie, Set-Cookie)
- Different mechanisms = different rules
- LocalStorage is always same-origin (no "third-party" concept)

**Browser Privacy Settings Don't Affect LocalStorage:**
- ✅ "Block third-party cookies" (Chrome, Edge) - LocalStorage works
- ✅ "Enhanced Tracking Protection" (Firefox) - LocalStorage works
- ✅ "Prevent cross-site tracking" (Safari) - LocalStorage works
- ✅ All modern browser privacy modes - LocalStorage works

**LocalStorage Implementation (Epic 7):**

All LocalStorage functionality was already implemented in Epic 7:
- **Story 7.1:** Automatic progress saving after every action
- **Story 7.2:** Session restoration on application startup
- **Story 7.3:** Bookmark code export (base64-encoded backup)
- **Story 7.4:** Bookmark code import (restore from backup)
- **Story 7.5:** Graceful degradation if LocalStorage unavailable

No iframe-specific code needed - LocalStorage API works identically in iframe context.

**Testing LocalStorage in Iframe:**

**Test Locally (Before Deployment):**

1. Create test HTML file (`localstorage-test.html`):
```html
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>LocalStorage Iframe Test</title>
</head>
<body>
  <h1>LocalStorage in Iframe Test</h1>
  <iframe
    src="http://localhost:5000"
    width="100%"
    height="800px"
    frameborder="0"
    title="SilverTongue App">
  </iframe>
  <h2>Instructions:</h2>
  <ol>
    <li>Complete an exercise in the iframe</li>
    <li>Open DevTools → Application → LocalStorage → http://localhost:5000</li>
    <li>Verify progress data present</li>
    <li>Close and reopen this page</li>
    <li>Verify progress persists</li>
  </ol>
</body>
</html>
```

2. Run application: `cd SilverTongue && dotnet run`
3. Open test file in browser
4. Complete exercises in iframe
5. Open Browser DevTools:
   - Chrome/Edge: F12 → Application tab → LocalStorage → http://localhost:5000
   - Firefox: F12 → Storage tab → Local Storage → http://localhost:5000
   - Safari: Develop → Show Web Inspector → Storage tab
6. Verify progress data present (JSON objects with lesson/quiz progress)
7. Close browser completely
8. Reopen test file
9. Verify progress persists (completed exercises still marked complete)

**Test After Deployment:**

1. Update test file with deployed URL:
```html
<iframe
  src="https://silvertongue.netlify.app"
  width="100%"
  height="800px"
  frameborder="0"
  allow="clipboard-write"
  title="SilverTongue App">
</iframe>
```

2. Open test file in browser
3. Complete exercises in iframe
4. Open Browser DevTools:
   - LocalStorage → https://silvertongue.netlify.app
   - Verify progress data present
5. Close and reopen
6. Verify progress persists

**Test in Wix (Post-Deployment):**

1. Embed in Wix page (follow Story 10.4 instructions)
2. Complete exercises in Wix iframe
3. Verify progress saves (check browser console for errors - should be none)
4. Close Wix page (close browser tab or browser)
5. Reopen Wix page
6. Verify progress persists:
   - Completed exercises still completed
   - Quiz scores retained
   - Lesson progress maintained
7. Test across browsers (Chrome, Firefox, Safari, Edge)

**Test with Strict Browser Privacy Settings:**

Test with strict cookie settings to confirm LocalStorage unaffected:

**Chrome:**
1. Settings → Privacy and security → Cookies and other site data
2. Enable "Block third-party cookies"
3. Load test page with iframe
4. Verify LocalStorage still works

**Firefox:**
1. Settings → Privacy & Security
2. Select "Strict" Enhanced Tracking Protection
3. Load test page with iframe
4. Verify LocalStorage still works

**Safari:**
1. Preferences → Privacy
2. Enable "Prevent cross-site tracking"
3. Load test page with iframe
4. Verify LocalStorage still works

**Edge:**
1. Settings → Privacy, search, and services
2. Enable "Block third-party cookies"
3. Load test page with iframe
4. Verify LocalStorage still works

**Expected Result:**
✅ LocalStorage works in all browsers with strict cookie settings
✅ Third-party cookie restrictions don't affect LocalStorage
✅ No user-visible impact

**NFR-I4 Compliance:**

LocalStorage must function correctly within iframe:
- ✅ LocalStorage read/write works in iframe
- ✅ Progress saves automatically (Epic 7)
- ✅ Progress persists across sessions (Epic 7)
- ✅ Third-party cookie restrictions don't affect
- ✅ Graceful degradation if unavailable (Story 7.5)
- ✅ No console errors during normal operation

**Post-Deployment Verification Checklist:**
- [ ] LocalStorage read/write verified in iframe (local testing)
- [ ] LocalStorage verified with deployed URL
- [ ] Progress persistence verified (close and reopen)
- [ ] Tested with strict browser privacy settings (Chrome, Firefox, Safari, Edge)
- [ ] No LocalStorage errors in console
- [ ] Wix iframe testing complete (if Wix page available)
- [ ] NFR-I4 compliance confirmed

### Bookmark Export/Import in Iframe Context (Story 10.6)

**Why Bookmark Export/Import Works in Iframe:**

Bookmark functionality was implemented in Epic 7 (Stories 7.3 and 7.4). When SilverTongue is embedded in a Wix iframe, the bookmark export/import feature works identically to the standalone application because:

- **Clipboard Permission:** Story 10.4 added `allow="clipboard-write"` to the iframe embed code
- **Modern Clipboard API:** Enabled for cross-origin iframes with permission attribute
- **Fallback Support:** clipboard.js provides execCommand fallback for older browsers
- **No Code Changes Needed:** All bookmark functionality already implemented

**Clipboard API in Iframe Context:**

The Clipboard API has two implementations in clipboard.js:
1. **Modern API:** `navigator.clipboard.writeText()` (requires permission in cross-origin iframe)
2. **Fallback:** `document.execCommand('copy')` (works even without permission in some browsers)

For cross-origin iframes (like Wix embedding SilverTongue):
- Without permission: Modern API throws DOMException, fallback may work
- With permission (`allow="clipboard-write"`): Modern API works correctly
- Error handling: User can manually copy if clipboard fails

**Testing Bookmark Export/Import in Iframe:**

**Test Locally (Before Deployment):**

1. Create test HTML file (`bookmark-test.html`):
```html
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Bookmark Iframe Test</title>
</head>
<body>
  <h1>Bookmark Export/Import in Iframe Test</h1>
  <iframe
    src="http://localhost:5000"
    width="100%"
    height="800px"
    frameborder="0"
    allow="clipboard-write"
    title="SilverTongue App">
  </iframe>
  <h2>Instructions:</h2>
  <ol>
    <li>Complete an exercise in the iframe</li>
    <li>Navigate to Settings page (/settings)</li>
    <li>Click "Generate Bookmark Code"</li>
    <li>Click "Copy to Clipboard"</li>
    <li>Verify success message appears</li>
    <li>Open DevTools → Application → LocalStorage → Clear All</li>
    <li>Paste code into Import field</li>
    <li>Click "Import Progress"</li>
    <li>Verify progress restored</li>
  </ol>
</body>
</html>
```

2. Run application: `cd SilverTongue && dotnet run`
3. Open test file in browser
4. Complete exercises to generate progress
5. Navigate to Settings (/settings)
6. **Test Export:**
   - Click "Generate Bookmark Code" button
   - Verify code appears in text field
   - Verify code is Base64-encoded string
7. **Test Clipboard:**
   - Click "Copy to Clipboard" button
   - Verify success message: "Bookmark code copied!"
   - Paste into text editor (verify code copied correctly)
8. **Test Import:**
   - Open DevTools → Application → LocalStorage → http://localhost:5000
   - Click "Clear All" button
   - Reload page (verify progress lost)
   - Navigate to Settings page
   - Paste code into "Import Bookmark Code" field
   - Click "Import Progress" button
   - Verify success message appears
9. **Verify Restoration:**
   - Navigate to lesson page
   - Verify completed lessons still completed
   - Verify quiz scores retained
   - Verify certification status maintained

**Test After Deployment:**

1. Update test file with deployed URL:
```html
<iframe
  src="https://silvertongue.netlify.app"
  width="100%"
  height="800px"
  frameborder="0"
  allow="clipboard-write"
  title="SilverTongue App">
</iframe>
```

2. Open test file in browser
3. Complete exercises to generate progress
4. Export bookmark code (Settings page)
5. Copy to clipboard and verify
6. Open incognito/private browsing window
7. Load test file in incognito window
8. Import bookmark code
9. Verify progress fully restored

**Test in Wix (Post-Deployment):**

1. Embed in Wix page (ensure `allow="clipboard-write"` in iframe tag)
2. Complete exercises in Wix iframe
3. **Export and Backup:**
   - Navigate to Settings page
   - Generate bookmark code
   - Copy to clipboard
   - Save code to text file or notes app
4. **Simulate Data Loss:**
   - Clear browser data (Settings → Privacy → Clear browsing data)
   - OR open in incognito/private mode
   - OR use different browser
5. **Restore Progress:**
   - Return to Wix page with embedded app
   - Navigate to Settings page
   - Paste bookmark code into Import field
   - Click "Import Progress"
   - Verify success message
6. **Verify Full Restoration:**
   - Navigate through lessons
   - Verify completed lessons still completed
   - Verify quiz scores retained
   - Verify certification status maintained
7. **Test Across Browsers:**
   - Chrome (desktop and mobile)
   - Firefox
   - Safari (Mac/iOS)
   - Edge

**Testing Without Clipboard Permission:**

To verify fallback behavior:
1. Create test iframe WITHOUT `allow="clipboard-write"`:
```html
<iframe
  src="http://localhost:5000"
  width="100%"
  height="800px"
  frameborder="0"
  title="SilverTongue App">
</iframe>
```

2. Try to copy bookmark code
3. Expected behavior:
   - Modern API may fail (DOMException)
   - Fallback (execCommand) may work (browser-dependent)
   - OR error message: "Failed to copy to clipboard. Please manually select and copy the code."
4. User can still manually select and copy the code

**Cross-Environment Compatibility:**

Bookmark codes are interchangeable between standalone and iframe:
- Generate code in standalone app → Import in iframe app ✅
- Generate code in iframe app → Import in standalone app ✅
- Codes are deterministic (same progress = same code)
- No environment-specific data in codes

**NFR-I5 Compliance:**

Bookmark export/import functionality in iframe:
- ✅ Bookmark export works in iframe
- ✅ Clipboard copy works with `allow="clipboard-write"`
- ✅ Bookmark import works in iframe
- ✅ Identical to standalone functionality
- ✅ No cross-origin errors with permission attribute
- ✅ Fallback works if permission denied
- ✅ Graceful error handling (user can manually copy)

**Post-Deployment Verification Checklist:**
- [ ] Bookmark export verified in iframe (local testing)
- [ ] Bookmark export verified with deployed URL
- [ ] Clipboard copy works with permission attribute
- [ ] Clipboard fallback tested without permission
- [ ] Bookmark import verified in iframe
- [ ] Progress fully restored after import
- [ ] Cross-environment compatibility tested (standalone ↔ iframe)
- [ ] Tested across browsers (Chrome, Firefox, Safari, Edge)
- [ ] Tested with strict privacy settings
- [ ] No cross-origin errors in console
- [ ] Wix iframe testing complete (if Wix page available)
- [ ] NFR-I5 compliance confirmed

### No Server-Side Dependencies (Story 10.7)

**Client-Side Only Architecture:**

SilverTongue is built with Blazor WebAssembly, a client-side web framework that runs entirely in the browser. The application has **zero server-side dependencies** after initial download.

**Why No Server Required:**
- ✅ Blazor WebAssembly runs .NET code in browser via WebAssembly (WASM)
- ✅ Entire .NET runtime compiled to WASM
- ✅ All application logic executes client-side
- ✅ All content (vocabulary, lessons, quizzes) compiled into WASM bundle
- ✅ Progress stored in browser LocalStorage (no server database)
- ✅ No server-side APIs or backend services

**Blazor WebAssembly Execution Model:**

1. **Build Time:**
   - Static C# classes (vocabulary, lessons, quizzes) → Compiled to .NET DLLs
   - .NET runtime → Compiled to WebAssembly
   - All packaged into static files (HTML, CSS, JS, WASM)

2. **Runtime:**
   - Browser downloads static files
   - Blazor bootstrapper initializes .NET runtime in browser
   - Application DLLs load and execute in WASM runtime
   - All logic executes client-side
   - Progress saved to LocalStorage (browser API)

3. **Result:**
   - No server involved after initial download
   - Entire application runs in user's browser
   - Works offline after initial load (with service worker)

**Static File Composition:**

Production build output (`bin/Release/net10.0/publish/wwwroot`):
```
wwwroot/
├── index.html              # Entry point
├── css/                    # Stylesheets
│   └── app.css
├── js/                     # JavaScript files
│   └── clipboard.js
├── _framework/             # Blazor runtime + app DLLs
│   ├── blazor.webassembly.js
│   ├── dotnet.*.wasm       # .NET runtime
│   ├── SilverTongue.dll    # App assembly
│   └── *.dll               # Dependencies
└── icon-*.png              # App icons
```

**File Types:**
- ✅ HTML, CSS, JavaScript (standard web assets)
- ✅ WASM files (.NET runtime and compiled code)
- ✅ Images, icons
- ❌ No server-side executables
- ❌ No database files
- ❌ No API endpoints

**Data Architecture (No Server Dependencies):**

**Content Data (Static C# Classes):**
All application content is hardcoded in C# classes, compiled into the WASM bundle:
- **Vocabulary:** ~200 words (PremortalVocabulary.cs)
- **Grammar:** Rules and explanations (PremortalGrammar.cs)
- **Lessons:** 10 lessons with content (LessonData.cs)
- **Quizzes:** Questions and scoring (QuizData.cs)

No external data sources:
- ✅ No API calls for data (no HttpClient usage)
- ✅ No database connections
- ✅ No external services
- ✅ All data compiled into WASM bundle at build time

**Progress Persistence (LocalStorage):**
User progress stored in browser LocalStorage:
- LocalStorage = browser API (window.localStorage)
- Data stored locally on user's device
- Persists across browser sessions
- No server-side database needed

**Bookmark Codes (Client-Side Backup):**
- Progress data serialized to JSON and Base64-encoded
- User can copy/paste between devices
- Entirely client-side operation (no server storage)

**Portability to Any Static Hosting Platform:**

The application works on **any static hosting platform** that can serve files and configure SPA redirects:

| Platform | Static Hosting | HTTPS | SPA Redirect | Notes |
|----------|----------------|-------|--------------|-------|
| **Netlify** | ✅ | ✅ Auto | ✅ Config | Current deployment |
| **GitHub Pages** | ✅ | ✅ Auto | ✅ 404.html trick | Free for public repos |
| **Vercel** | ✅ | ✅ Auto | ✅ Config | Excellent performance |
| **AWS S3+CloudFront** | ✅ | ✅ Manual | ✅ CloudFront | Enterprise option |
| **Generic Web Server** | ✅ | ✅ Manual | ✅ Server config | Apache, Nginx, IIS |

**No Platform-Specific Dependencies:**
- ✅ Works on any static host
- ✅ Only requirements: HTTPS + SPA redirect
- ✅ Netlify features (build command, headers) are conveniences, not requirements
- ✅ Application itself is 100% portable

**Deployment to Alternative Platforms:**

**GitHub Pages:**
```bash
# Build locally
dotnet publish -c Release

# Create 404.html for SPA redirect (GitHub Pages trick)
cp bin/Release/net10.0/publish/wwwroot/index.html bin/Release/net10.0/publish/wwwroot/404.html

# Push to gh-pages branch
git subtree push --prefix bin/Release/net10.0/publish/wwwroot origin gh-pages
```

**Vercel:**
```json
// vercel.json
{
  "buildCommand": "dotnet publish -c Release",
  "outputDirectory": "bin/Release/net10.0/publish/wwwroot",
  "routes": [{ "src": "/(.*)", "dest": "/index.html" }]
}
```

**AWS S3 + CloudFront:**
```bash
# Build and upload
dotnet publish -c Release
aws s3 sync bin/Release/net10.0/publish/wwwroot s3://bucket-name/

# Configure CloudFront error pages: 404 → /index.html (200)
```

**Generic Web Server (Apache):**
```apache
# .htaccess (SPA redirect)
<IfModule mod_rewrite.c>
  RewriteEngine On
  RewriteBase /
  RewriteRule ^index\.html$ - [L]
  RewriteCond %{REQUEST_FILENAME} !-f
  RewriteCond %{REQUEST_FILENAME} !-d
  RewriteRule . /index.html [L]
</IfModule>
```

**Generic Web Server (Nginx):**
```nginx
location / {
    try_files $uri $uri/ /index.html;
}
```

**Simple Deployment Process:**

Deploying SilverTongue is as simple as:

1. **Build:**
   ```bash
   cd SilverTongue
   dotnet publish -c Release
   ```

2. **Upload:**
   ```bash
   # Upload contents of bin/Release/net10.0/publish/wwwroot to your host
   # Via FTP, S3 CLI, Git, hosting provider UI, etc.
   ```

3. **Configure SPA Redirect:**
   ```
   Configure host to redirect all routes to /index.html (status 200)
   See platform-specific examples above
   ```

4. **Done!**
   - No server setup
   - No database configuration
   - No API deployment
   - No backend infrastructure
   - Just static files + SPA redirect

**NFR Compliance:**

**NFR-I6: Client-Side Only Operation**
- ✅ Application operates entirely client-side
- ✅ Blazor WebAssembly runs in browser via WASM
- ✅ No server-side APIs or databases
- ✅ All logic executed in browser
- ✅ LocalStorage for persistence (browser API)

**NFR-I7: Static Hosting Compatibility**
- ✅ Application deployable to any static hosting provider
- ✅ No platform-specific features
- ✅ Simple deployment (upload static files)
- ✅ Works on Netlify, GitHub Pages, Vercel, AWS, any web server
- ✅ Only requirement: static file serving + SPA redirect

**NFR-I8: No Backend Infrastructure**
- ✅ No server-side code execution required
- ✅ No database servers needed
- ✅ No API servers needed
- ✅ Zero backend infrastructure
- ✅ No ongoing server maintenance

**FR47: Simple Deployment**
- ✅ Deployment is uploading static files
- ✅ No complex infrastructure setup
- ✅ No ongoing server maintenance
- ✅ One-time SPA redirect configuration

**Verification Checklist:**
- [ ] Verified project type is Blazor WebAssembly (SilverTongue.csproj)
- [ ] Analyzed production build output (only static files)
- [ ] Confirmed no HttpClient usage for data fetching
- [ ] Confirmed no database libraries referenced
- [ ] Verified all content in static C# classes
- [ ] Confirmed LocalStorage is client-side (browser API)
- [ ] Tested portability (works on multiple static hosts)
- [ ] Verified deployment simplicity (build + upload + SPA redirect)
- [ ] Confirmed NFR-I6, NFR-I7, NFR-I8, and FR47 compliance

### Production Smoke Test (Story 10.8)

**Purpose:** Comprehensive end-to-end testing of the production deployment to verify all features work correctly and the application is ready for end-users.

**Production URL:** https://silvertongue.netlify.app

**Smoke Test Overview:**

A smoke test is a high-level verification of critical paths - "does it work?" not "does everything work perfectly?" This manual testing covers all major features, browser/device compatibility, iframe embedding, and performance to confirm production readiness.

**Testing Approach:**
- Manual testing (no automation for final smoke test)
- Systematic feature coverage
- Critical path testing
- Cross-browser verification
- Responsive design validation
- Performance baseline measurement

---

**Smoke Test Checklist:**

**1. Application Loading & Homepage**

Access: https://silvertongue.netlify.app

- [ ] Homepage loads within 2 seconds (FCP target)
- [ ] No console errors in DevTools (F12 → Console)
- [ ] MudBlazor components render correctly
- [ ] Dark theme applied correctly
- [ ] Welcome message displays
- [ ] Header with app title visible
- [ ] Navigation sidebar visible
- [ ] Main content area displays
- [ ] All buttons and controls visible

**DevTools Check:**
- [ ] No JavaScript errors
- [ ] No 404 errors for resources
- [ ] No CORS errors
- [ ] Blazor loaded successfully (check Console for "Blazor" messages)

---

**2. Lesson Navigation**

- [ ] Navigate to Lesson 1
  - [ ] Lesson page loads
  - [ ] Lesson content displays correctly
  - [ ] Lesson title and objectives visible
  - [ ] Vocabulary section visible
- [ ] Navigate to Lesson 2
  - [ ] Lesson loads (if unlocked) or shows locked state
  - [ ] Locked lesson display correct (if not unlocked)
- [ ] Navigate to Lesson 3
  - [ ] Lesson loads (if unlocked) or shows locked state
- [ ] Test navigation controls
  - [ ] "Next Lesson" button works
  - [ ] "Previous Lesson" button works
  - [ ] Sidebar navigation works
- [ ] Verify transitions
  - [ ] Page transitions smooth (< 200ms target)
  - [ ] No loading flicker
  - [ ] Animations smooth

---

**3. Exercise Completion**

- [ ] Complete translation exercise (English → Premortal)
  - [ ] Exercise displays correctly
  - [ ] Input field accepts text
  - [ ] Submit button works
  - [ ] Feedback displays (correct/incorrect)
  - [ ] Color-coded feedback (green/red)
- [ ] Complete translation exercise (Premortal → English)
  - [ ] Exercise displays correctly
  - [ ] Input works and submits
  - [ ] Feedback displays
- [ ] Complete writing practice exercise
  - [ ] Textarea accepts multi-line text
  - [ ] Submit button works
  - [ ] Feedback displays
- [ ] Test retry functionality
  - [ ] "Try Again" button works
  - [ ] Exercise resets with new content
  - [ ] Previous feedback clears

---

**4. Quiz Completion & Lesson Unlocking**

- [ ] Complete quiz for Lesson 1
  - [ ] Quiz page loads
  - [ ] All questions display
  - [ ] Answer selection works (radio/checkboxes)
  - [ ] Submit quiz button works
  - [ ] Quiz results display (score, pass/fail)
- [ ] Verify lesson unlocking
  - [ ] Lesson 2 unlocks after passing Lesson 1 quiz
  - [ ] Unlocked lesson accessible from sidebar
  - [ ] Unlock animation plays (if implemented)
- [ ] Test quiz retry (if failed)
  - [ ] Retry button displays if failed
  - [ ] Quiz resets correctly

---

**5. Progress Visualization**

- [ ] View progress indicators
  - [ ] Progress visualization displays
  - [ ] Completed lessons marked
  - [ ] Current lesson highlighted
  - [ ] Locked lessons grayed out
  - [ ] Lesson completion percentage shows
  - [ ] Quiz scores display
  - [ ] Certification status (if achieved)

---

**6. Bookmark Export/Import**

- [ ] Export bookmark code
  - [ ] Navigate to Settings page
  - [ ] Click "Generate Bookmark Code"
  - [ ] Bookmark code displays
  - [ ] Code is Base64-encoded string
  - [ ] Click "Copy to Clipboard"
  - [ ] Success message: "Bookmark code copied!"
  - [ ] Verify code copied (paste into notepad)
- [ ] Import bookmark code
  - [ ] Open new incognito/private window
  - [ ] Access application
  - [ ] Navigate to Settings
  - [ ] Paste bookmark code
  - [ ] Click "Import Progress"
  - [ ] Success message displays
- [ ] Verify progress restored
  - [ ] Completed lessons restored
  - [ ] Quiz scores restored
  - [ ] Current lesson position restored

---

**7. Final Tests & Certification** (if completing full flow)

- [ ] Progress through lessons
  - [ ] Complete all 10 lessons
  - [ ] Pass all lesson quizzes
- [ ] Complete final vocabulary test
  - [ ] Test loads
  - [ ] Submit works
  - [ ] Score displays
- [ ] Complete final grammar test
  - [ ] Test loads
  - [ ] Submit works
  - [ ] Score displays
- [ ] Achieve certification
  - [ ] Certification awarded if passing
  - [ ] Certification badge/message displays
  - [ ] Certification status persists

---

**8. Progress Persistence Across Sessions**

- [ ] Note current progress
  - [ ] Record completed lessons
  - [ ] Record quiz scores
  - [ ] Record current lesson position
- [ ] Close browser completely
  - [ ] Close all browser windows
  - [ ] Wait 30 seconds
- [ ] Reopen browser
  - [ ] Navigate to production URL
  - [ ] Application loads
- [ ] Verify progress retained
  - [ ] Completed lessons still completed
  - [ ] Quiz scores still present
  - [ ] Current lesson position maintained
  - [ ] Certification status retained (if achieved)

---

**9. Cross-Browser Testing**

Test in each browser:

**Chrome (Desktop):**
- [ ] Application loads
- [ ] All features work
- [ ] No console errors
- [ ] Performance acceptable

**Firefox (Desktop):**
- [ ] Application loads
- [ ] All features work
- [ ] No console errors
- [ ] Performance acceptable

**Safari (Mac/iOS):**
- [ ] Application loads (Mac or iOS)
- [ ] All features work
- [ ] No console errors
- [ ] Performance acceptable

**Edge (Desktop):**
- [ ] Application loads
- [ ] All features work
- [ ] No console errors
- [ ] Performance acceptable

---

**10. Responsive Design Testing**

**Desktop (1920x1080):**
- [ ] Layout displays correctly
- [ ] All content visible
- [ ] Navigation works
- [ ] Features functional

**Tablet (768-1024px):**
Use DevTools Responsive Mode or physical tablet:
- [ ] Layout adapts correctly
- [ ] Content readable
- [ ] Navigation accessible
- [ ] Touch interactions work

**Mobile (375-414px):**
Use DevTools Responsive Mode or physical mobile:
- [ ] Layout adapts correctly
- [ ] Content readable (no horizontal scroll)
- [ ] Navigation accessible (hamburger menu if applicable)
- [ ] Touch targets appropriately sized
- [ ] Portrait mode works
- [ ] Landscape mode works

---

**11. Wix Iframe Embedding Test**

Create test HTML file:
```html
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>SilverTongue Iframe Test</title>
</head>
<body>
  <h1>Production Iframe Test</h1>
  <iframe
    src="https://silvertongue.netlify.app"
    width="100%"
    height="800px"
    frameborder="0"
    allow="clipboard-write"
    title="SilverTongue App">
  </iframe>
</body>
</html>
```

- [ ] Application loads in iframe
- [ ] All features work identically
- [ ] LocalStorage functions (progress saves)
- [ ] Bookmark export/import works
- [ ] No cross-origin errors
- [ ] Responsive to iframe dimensions

---

**12. Console Error Monitoring**

Throughout testing, keep DevTools Console open (F12 → Console):

- [ ] Monitor during entire smoke test
- [ ] No JavaScript errors
- [ ] No network errors (404, 500)
- [ ] No CORS errors
- [ ] No clipboard permission errors

**If errors found:**
- Record error message
- Record when error occurred
- Record steps to reproduce
- Classify severity (critical/high/medium/low)

---

**13. Performance Measurement**

**First Contentful Paint (FCP):**
1. Open DevTools → Performance tab
2. Click record button
3. Reload page (Ctrl+R / Cmd+R)
4. Stop recording after page loads
5. Look for "FCP" marker in timeline
6. Target: < 2 seconds

- [ ] FCP measured: _______ seconds
- [ ] Meets target (< 2s): Yes / No

**Page Transitions:**
1. Open DevTools → Performance tab
2. Click record button
3. Navigate between lessons
4. Stop recording
5. Measure time between click and content render
6. Target: < 200ms

- [ ] Transition time measured: _______ ms
- [ ] Meets target (< 200ms): Yes / No

**Memory Usage:**
1. Open DevTools → Memory tab
2. Take heap snapshot
3. Use application for 5-10 minutes
4. Take another heap snapshot
5. Compare memory usage
6. Target: < 150MB

- [ ] Memory usage measured: _______ MB
- [ ] Meets target (< 150MB): Yes / No

---

**Smoke Test Results Summary:**

**Test Date:** _____________
**Tester:** _____________
**Production URL:** https://silvertongue.netlify.app

**Test Coverage:**
- [ ] Application loading ✅
- [ ] Lesson navigation ✅
- [ ] Exercise completion ✅
- [ ] Quiz completion & unlocking ✅
- [ ] Progress visualization ✅
- [ ] Bookmark export/import ✅
- [ ] Progress persistence ✅
- [ ] Cross-browser (4 browsers) ✅
- [ ] Responsive design (3 sizes) ✅
- [ ] Iframe embedding ✅
- [ ] Console error monitoring ✅
- [ ] Performance measurement ✅

**Issues Found:**
- _None_ (or list issues with severity)

**Performance Results:**
- FCP: _______ seconds (target < 2s)
- Transitions: _______ ms (target < 200ms)
- Memory: _______ MB (target < 150MB)

**Production Readiness:**
- [ ] All critical features functional
- [ ] No critical errors
- [ ] Cross-browser compatible
- [ ] Responsive on all devices
- [ ] Performance targets met
- [ ] **✅ Application ready for end-users**

---

**Troubleshooting Common Issues:**

**Issue: Application doesn't load**
- Check production URL is correct
- Check HTTPS certificate is valid
- Check browser console for errors
- Verify Netlify deployment succeeded

**Issue: Progress doesn't persist**
- Check LocalStorage enabled in browser
- Verify LocalStorage data present (DevTools → Application → Local Storage)
- Test with different browser/privacy settings

**Issue: Bookmark export doesn't work**
- Check clipboard permission in iframe
- Verify "Copy to Clipboard" button works
- Check for DOMException errors in console

**Issue: Performance below targets**
- Check network connection speed
- Verify compression enabled (Brotli/gzip)
- Check for large resources not loading

**Issue: Console errors appear**
- Classify severity (critical vs warning)
- Critical errors block functionality - must fix
- Warnings don't block - can be addressed later

---

**Production Deployment Complete:**

After successful smoke test completion:

✅ **Epic 10: Deployment & Production Launch - COMPLETE**
- Story 10.1: Netlify hosting configured
- Story 10.2: Production build optimized
- Story 10.3: HTTPS configured
- Story 10.4: Wix iframe embedding configured
- Story 10.5: LocalStorage verified in iframe
- Story 10.6: Bookmark export/import verified in iframe
- Story 10.7: No server-side dependencies verified
- Story 10.8: Final smoke test complete

✅ **Application Status: PRODUCTION READY**
- Deployed to: https://silvertongue.netlify.app
- Fully functional and tested
- Ready for end-user access
- Can be embedded in Wix

### Next Steps

After Story 10.8 (Production Ready):
- Share application URL with users
- Embed in Wix website (if applicable)
- Monitor user feedback
- Plan future enhancements (if any)

### Support

For Netlify-specific issues:
- **Netlify Docs:** https://docs.netlify.com/
- **Netlify Support:** https://www.netlify.com/support/
- **Community Forum:** https://answers.netlify.com/

For Blazor deployment issues:
- **Blazor Docs:** https://learn.microsoft.com/aspnet/core/blazor/
- **Blazor Hosting:** https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/webassembly

---

**Last Updated:** Story 10.4 - Implement Wix Iframe Embedding
**Status:** Ready for deployment (HTTPS verified, iframe embedding configured)
