using System.Text.Json;

namespace PharmacovigilanceSignalRouter.Api;

public static class RenderService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string Overview() => Layout(
        "Pharmacovigilance Signal Router",
        "/",
        $$"""
        <section class="section">
          <div class="sh"><h2>Operator Snapshot</h2><div class="note">biotech · diagnostics · safety signal routing</div></div>
          <div class="kpis">
            {{Metric("3", "signal clusters", "Synthetic adverse-event and literature signal clusters across active safety lanes.", "cyan")}}
            {{Metric("2", "current lanes", "Two lanes are current enough to route without a freshness refresh.", "green")}}
            {{Metric("6", "open gaps", "Intake, seriousness, coding, reporting, follow-up, and signal-review gaps stay visible.", "plum")}}
            {{Metric("4", "escalation blocks", "Four issues still block clean escalation or committee closure.", "red")}}
            {{Metric("3", "evidence risks", "Case intake, seriousness assessment, and MedDRA coding still need repair.", "amber")}}
            {{Metric("3", "reporting risks", "Follow-up, aggregate reporting, and signal review are not committee-safe yet.", "red")}}
          </div>
        </section>
        <section class="section">
          <div class="sh"><h2>Why this lane matters</h2><div class="note">biotech / diagnostics / csharp</div></div>
          <div class="stack">
            <div class="src"><div class="src-name">safety confidence</div><div class="src-tit">Stop weak signal packets from slipping into committee review</div><p>Safety teams need one board where intake completeness, medical seriousness review, MedDRA coding, follow-up closure, aggregate reporting evidence, and named signal actions stay readable together.</p></div>
          </div>
        </section>
        """
    );

    public static string SignalLane() => Layout(
        "Pharmacovigilance Signal Router: Signal Lane",
        "/signal-lane",
        $$"""
        <section class="section">
          <div class="sh"><h2>Signal Lane</h2><div class="note">owner · focus · next action</div></div>
          <table class="ttbl" tabindex="0">
            <thead><tr><th>Lane</th><th>Owner</th><th>Status</th><th>Focus</th><th>Next action</th></tr></thead>
            <tbody>
              {{string.Join("", SampleData.SignalLane.Select(lane => $$"""
                <tr>
                  <td><b>{{lane.Lane}}</b><br />{{lane.Note}}</td>
                  <td>{{lane.Owner}}</td>
                  <td><span class="st {{SeverityClass(lane.Status)}}">{{lane.Status}}</span></td>
                  <td>{{lane.Focus}}</td>
                  <td>{{lane.NextAction}}</td>
                </tr>
              """))}}
            </tbody>
          </table>
        </section>
        """
    );

    public static string CaseRouting() => Layout(
        "Pharmacovigilance Signal Router: Case Routing",
        "/case-routing",
        $$"""
        <section class="section">
          <div class="sh"><h2>Case Routing</h2><div class="note">severity · owner · subject</div></div>
          <table class="ttbl" tabindex="0">
            <thead><tr><th>Risk</th><th>Owner</th><th>Subject</th><th>Observed state</th></tr></thead>
            <tbody>
              {{string.Join("", SampleData.Payload.Gaps.Select(gap => $$"""
                <tr>
                  <td><span class="st {{SeverityClass(gap.Severity)}}">{{gap.Severity}}</span><br /><b>{{gap.ControlFamily}}</b></td>
                  <td>{{OwnerForGap(gap.ControlFamily)}}</td>
                  <td>{{gap.Subject}}</td>
                  <td>{{gap.ObservedState}}</td>
                </tr>
              """))}}
            </tbody>
          </table>
        </section>
        """
    );

    public static string SafetyPosture() => Layout(
        "Pharmacovigilance Signal Router: Safety Posture",
        "/safety-posture",
        $$"""
        <section class="section">
          <div class="sh"><h2>Safety Posture</h2><div class="note">packet readiness · blocker · timing</div></div>
          <div class="board">
            {{string.Join("", SampleData.SafetyPosture.Select(packet => $$"""
              <article class="pcard">
                <div class="ptop">
                  <div class="pnum">{{packet.ReadinessScore}}%</div>
                  <div class="ppri">{{packet.Owner}}</div>
                </div>
                <h3>{{packet.Lane}}</h3>
                <p class="pdesc">{{packet.DecisionNote}}</p>
                <ul class="check">
                  <li>{{packet.Blocker}}</li>
                  <li>{{packet.ReviewWindowHours}} hours to the next safety review checkpoint</li>
                  <li>Status: <span class="st {{SeverityClass(packet.Status)}}">{{packet.Status}}</span></li>
                </ul>
                <div class="pfoot"><code>{{packet.CaseId}}</code></div>
              </article>
            """))}}
          </div>
        </section>
        """
    );

    public static string Verification() => Layout(
        "Pharmacovigilance Signal Router: Verification",
        "/verification",
        $$"""
        <section class="section">
          <div class="sh"><h2>Verification</h2><div class="note">operator-safe claims only</div></div>
          <div class="stack">
            {{VerificationCard(
                "This repo uses synthetic pharmacovigilance evidence only; no patient-identifiable, tenant, or sponsor-confidential safety data is published.",
                "No patient-identifiable, clinician, or sponsor-confidential safety data appears anywhere in this repo or its public API."
            )}}
            {{VerificationCard(
                "The control plane is rooted in case intake, seriousness review, MedDRA coding, follow-up closure, aggregate reporting, and signal committee readiness.",
                "Every row in the Signal Lane and Case Routing tables maps to a named pharmacovigilance workflow stage, not a generic status label."
            )}}
            {{VerificationCard(
                "This is a biotech / diagnostics operator surface, not a compliance-overclaim page.",
                "No claim of GVP, FDA, EMA, or pharmacovigilance compliance is made anywhere on this site."
            )}}
          </div>
        </section>
        """
    );

    public static string Docs() => Layout(
        "Pharmacovigilance Signal Router: Docs",
        "/docs",
        $$"""
        <section class="section">
          <div class="sh"><h2>Proof you can run</h2><div class="note">checkable claim, exact command</div></div>
          <div class="stack">
            <div class="src"><div class="src-name">tests pass</div><div class="src-tit"><code>dotnet test</code></div><p>Runs the full xUnit suite against the analysis and render services.</p></div>
            <div class="src"><div class="src-name">same data, no server</div><div class="src-tit"><code>dotnet run --project src/PharmacovigilanceSignalRouter.Api -- --demo</code></div><p>Prints the summary and signal-lane rows of the same synthetic data as JSON, straight to the console.</p></div>
            <div class="src"><div class="src-name">rebuild the static site</div><div class="src-tit"><code>dotnet run --project src/PharmacovigilanceSignalRouter.Api -- --prerender</code></div><p>Regenerates every route in <code>site/</code> from the same source this page is built from.</p></div>
          </div>
        </section>
        <section class="section">
          <div class="sh"><h2>Routes and API</h2><div class="note">what's public</div></div>
          <div class="stack">
            <div class="src"><div class="src-name">routes</div><div class="src-tit">Public proof surface</div><p><code>/</code>, <code>/signal-lane</code>, <code>/case-routing</code>, <code>/safety-posture</code>, <code>/verification</code>, <code>/docs</code></p></div>
            <div class="src"><div class="src-name">api</div><div class="src-tit">Static JSON</div><p><a href="/api/dashboard/summary.json"><code>/api/dashboard/summary.json</code></a>, <a href="/api/signal-lane.json"><code>/api/signal-lane.json</code></a>, <a href="/api/case-routing.json"><code>/api/case-routing.json</code></a>, <a href="/api/safety-posture.json"><code>/api/safety-posture.json</code></a>, <a href="/api/verification.json"><code>/api/verification.json</code></a>, <a href="/api/sample.json"><code>/api/sample.json</code></a>. The local server serves the same paths without the .json suffix.</p></div>
          </div>
        </section>
        <section class="section">
          <div class="sh"><h2>Origin</h2><div class="note">why this repo exists</div></div>
          <div class="stack solo">
            <div class="src"><div class="src-name">pattern extension</div><div class="src-tit">Not a pharmacovigilance-background claim</div><p>This repo exists to show that Kinetic Gain's control-plane pattern extends cleanly into biotech and diagnostics safety operations. The primitive isn't generic "drug safety monitoring," it's incomplete case intake packets that still need seriousness rationale, MedDRA coding drift that can distort signal quality, overdue follow-up that weakens escalation, and aggregate reporting a committee can actually trust. Full origin note in the repo's <code>docs/ORIGIN.md</code>.</p></div>
          </div>
        </section>
        """
    );

    public static string NotFound() => Layout(
        "Page not found",
        "404",
        """
        <section class="section">
          <div class="sh"><h2>Page not found</h2></div>
          <p>This address does not exist on this site. <a href="/">Back to the overview</a></p>
        </section>
        """
    );

    public static string Sample() => JsonSerializer.Serialize(new
    {
        summary = AnalysisService.Summary(),
        signalLane = SampleData.SignalLane,
        caseRouting = SampleData.Payload.Gaps,
        safetyPosture = SampleData.SafetyPosture,
        sample = SampleData.Payload
    }, JsonOptions);

    private static string VerificationCard(string title, string closing) =>
        $$"""<div class="src"><div class="src-name">verification</div><div class="src-tit">{{title}}</div><p>{{closing}}</p></div>""";

    private static string Metric(string value, string label, string help, string tone) =>
        $$"""<div class="kpi {{tone}}"><div class="v">{{value}}</div><div class="lbl">{{label}}</div><div class="h">{{help}}</div></div>""";

    private static string OwnerForGap(string family) => family switch
    {
        "Case Intake" => "Safety Operations",
        "Seriousness Assessment" => "Medical Review",
        "MedDRA Coding" => "Case Processing",
        "Aggregate Reporting" => "Regulatory Affairs",
        "Follow-Up" => "Patient Safety",
        "Signal Review" => "Signal Committee",
        _ => "Safety Operations"
    };

    private static string SeverityClass(string value) => value switch
    {
        "high" or "red" => "red",
        "medium" or "yellow" => "yellow",
        "green" or "low" => "green",
        _ => "info"
    };

    public static string Layout(string title, string active, string body)
    {
        var nav = new[]
        {
            Nav("/", "Overview"),
            Nav("/signal-lane", "Signal Lane"),
            Nav("/case-routing", "Case Routing"),
            Nav("/safety-posture", "Safety Posture"),
            Nav("/verification", "Verification"),
            Nav("/docs", "Docs")
        };

        var navHtml = string.Join("", nav.Select(item =>
            item.Href == active
                ? $"""<a class="navchip active" href="{item.Href}">{item.Label}</a>"""
                : $"""<a class="navchip" href="{item.Href}">{item.Label}</a>"""));

        // The commercial pitch and "why this exists" framing live once, on
        // Overview. Every other route drops the sidebar entirely instead of
        // re-reading it, see docs/ORIGIN.md and the CHANGELOG for why.
        var isHome = active == "/";
        var herorowClass = isHome ? "herorow" : "herorow solo";
        var asideHtml = isHome
            ? """
              <aside class="side">
                <div class="bluf"><div class="lbl">Overview</div><p><strong>Safety-signal routing, evidence posture, and review-safe board operations for biotech teams.</strong><br />A sample operator surface for regulated pharmacovigilance workflows, running on synthetic data.</p></div>
                <div class="corr"><div class="lbl">Proof layer</div><p><strong>.NET API + static operator shell.</strong><br />The repo models intake packets, coding drift, follow-up pressure, reporting evidence, and committee readiness without pretending to be a live tenant integration.</p></div>
                <div class="corr"><div class="lbl">Why it matters</div><p>Drug-safety teams need signal posture in one lane, not scattered across inboxes, spreadsheets, and committee decks.</p></div>
                <div class="bluf"><div class="lbl">What this is, and isn't</div><p>A pattern-extension proof: it shows the Kinetic Gain control-plane model applied to pharmacovigilance workflows. It is not a claim of GVP, FDA, or EMA compliance, and not an assertion of pharmacovigilance domain background. See <a href="/docs">Docs</a> for the full origin note.</p></div>
              </aside>
              """
            : "";

        return $$$"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
          <meta charset="utf-8" />
          <meta name="viewport" content="width=device-width, initial-scale=1" />
          <title>{{{title}}}</title>
          <link rel="icon" type="image/svg+xml" href="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 32 32'%3E%3Crect width='32' height='32' rx='7' fill='%23070a0f'/%3E%3Ctext x='16' y='22' font-family='sans-serif' font-size='15' font-weight='700' text-anchor='middle' fill='%23e9f3ff'%3EKG%3C/text%3E%3C/svg%3E" />
          <meta name="description" content="Sample pharmacovigilance safety-signal routing surface from Kinetic Gain: case intake, seriousness review, MedDRA coding and signal committee readiness, on synthetic data." />
          {{{(active == "404" ? "<meta name=\"robots\" content=\"noindex\" />" : $"<link rel=\"canonical\" href=\"https://safety.kineticgain.com{(active == "/" ? "/" : active + "/")}\" />")}}}
          <style>
            :root{--bg:#070a0f;--panel:#0b1220;--line:rgba(120,255,170,.18);--line2:rgba(120,255,170,.10);--text:#e9f3ff;--muted:rgba(233,243,255,.72);--muted2:rgba(233,243,255,.55);--bert:#37ff8b;--bert2:#19c7ff;--warn:#ffcc66;--bad:#ff5c7a;--shadow:0 18px 60px rgba(0,0,0,.55);--mono:ui-monospace,SFMono-Regular,Menlo,Monaco,Consolas,"Liberation Mono","Courier New",monospace;--sans:ui-sans-serif,system-ui,-apple-system,Segoe UI,Roboto,Helvetica,Arial}
            *{box-sizing:border-box} body{margin:0;font-family:var(--sans);color:var(--text);background:radial-gradient(1200px 600px at 20% -10%, rgba(55,255,139,.18), transparent 60%),radial-gradient(900px 520px at 90% 0%, rgba(25,199,255,.16), transparent 55%),linear-gradient(180deg,#05070c 0%,#070a0f 35%,#05070c 100%)}
            .wrap{max-width:1280px;margin:0 auto;padding:24px 22px 80px}.topbar{display:flex;justify-content:space-between;gap:14px;border-bottom:1px solid var(--line2);padding-bottom:14px;margin-bottom:22px;font-family:var(--mono);font-size:11px;letter-spacing:.16em;color:var(--muted);text-transform:uppercase}.topbar .left{color:var(--bert)}
            .herorow{display:grid;grid-template-columns:1.5fr .9fr;gap:18px}@media (max-width:1000px){.herorow{grid-template-columns:1fr}} .herorow.solo{grid-template-columns:1fr}
            .hero,.src,.pcard,.kpi,.bluf,.corr{background:linear-gradient(180deg, rgba(11,18,32,.95), rgba(8,14,26,.92));border:1px solid var(--line);box-shadow:var(--shadow)}
            .hero{border-radius:22px;padding:28px 28px 24px;border-top:2px solid var(--bert2)} .hero h1{font-size:60px;line-height:.95;margin:0 0 18px;font-weight:800}@media (max-width:700px){.hero h1{font-size:42px}} .hero p{color:var(--muted);font-size:15px;line-height:1.55;max-width:680px;margin:0 0 18px}
            .chiprow,.navrow{display:flex;flex-wrap:wrap;gap:8px}.navrow{margin-top:18px}.meta-chip,.navchip,.ppri,.st,code{font-family:var(--mono)} .meta-chip,.navchip{font-size:11px;color:var(--muted);padding:7px 12px;border-radius:999px;border:1px solid var(--line);background:rgba(6,10,18,.4);text-decoration:none}.navchip.active{color:#071017;background:linear-gradient(135deg,var(--bert),var(--bert2));font-weight:700}
            .side{display:flex;flex-direction:column;gap:14px}.bluf,.corr{border-radius:14px;padding:16px 18px}.bluf{border-left:4px solid var(--warn)}.corr{border-left:4px solid var(--bert)}.lbl{font-family:var(--mono);font-size:10px;letter-spacing:.18em;text-transform:uppercase}.bluf .lbl{color:var(--warn)} .corr .lbl{color:var(--bert)} .bluf p,.corr p,.src p,.pcard .pdesc,.kpi .h{color:var(--muted);line-height:1.55}
            .section{margin-top:34px}.sh{display:flex;justify-content:space-between;gap:14px;padding-bottom:10px;border-bottom:1px solid var(--line2);margin-bottom:14px}.sh h2{margin:0;font-size:24px;font-weight:600}.sh .note{font-family:var(--mono);font-size:11px;color:var(--muted2);letter-spacing:.16em;text-transform:uppercase}
            .kpis{display:grid;grid-template-columns:repeat(6,1fr);gap:12px}@media (max-width:1100px){.kpis{grid-template-columns:repeat(3,1fr)}}@media (max-width:640px){.kpis{grid-template-columns:repeat(2,1fr)}} .kpi{border-radius:14px;padding:14px 14px 12px}.kpi .v{font-size:26px;font-weight:600}.kpi .lbl{font-size:10px;letter-spacing:.18em;text-transform:uppercase;color:var(--muted);margin-top:6px}.cyan .v{color:var(--bert2)} .green .v{color:var(--bert)} .plum .v{color:#b88cff} .amber .v,.yellow{color:var(--warn)} .red .v,.red{color:var(--bad)}
            .stack{display:grid;grid-template-columns:repeat(3,1fr);gap:12px}@media (max-width:1100px){.stack{grid-template-columns:repeat(2,1fr)}}@media (max-width:640px){.stack{grid-template-columns:1fr}} .stack.solo{grid-template-columns:1fr} .src{border-radius:16px;padding:16px}.src-name{font-family:var(--mono);font-size:11px;color:var(--bert);letter-spacing:.2em;text-transform:uppercase}.src-tit{margin:8px 0 6px;font-size:17px;font-weight:600}
            .ttbl{width:100%;border-collapse:separate;border-spacing:0;border:1px solid var(--line);border-radius:14px;overflow:hidden}.ttbl th,.ttbl td{padding:13px 14px;text-align:left;font-size:13.5px;vertical-align:top}.ttbl thead th{font-family:var(--mono);font-size:11px;letter-spacing:.16em;text-transform:uppercase;color:var(--muted2);border-bottom:1px solid var(--line);background:rgba(11,18,32,.5)}.ttbl td,.ttbl td *{color:var(--muted)}.ttbl b{color:var(--text)}
            .board{display:grid;grid-template-columns:repeat(3,1fr);gap:14px}@media (max-width:1000px){.board{grid-template-columns:1fr}} .pcard{border-radius:16px;padding:18px 20px;display:flex;flex-direction:column}.ptop{display:flex;justify-content:space-between;align-items:center;margin-bottom:8px}.pnum{font-family:var(--mono);font-size:22px;font-weight:600;color:var(--bert)}.ppri{font-size:10px;padding:5px 10px;border-radius:999px;border:1px solid var(--line);color:var(--bert);letter-spacing:.14em;background:rgba(55,255,139,.06)}.pcard h3{margin:6px 0 8px;font-size:19px}.check{list-style:none;padding:0;margin:0 0 14px}.check li{display:grid;grid-template-columns:18px 1fr;gap:10px;padding:6px 0;font-size:13.5px;color:var(--muted)}.check li:before{content:"";width:14px;height:14px;border:1px solid var(--line);border-radius:3px;background:rgba(6,10,18,.4);margin-top:3px}
            .st{font-size:10px;padding:4px 9px;border-radius:6px;letter-spacing:.1em;text-transform:uppercase;border:1px solid currentColor;display:inline-block}.st.green{color:var(--bert)}.st.yellow{color:var(--warn)}.st.red{color:var(--bad)}.st.info{color:var(--bert2)}
            .footer{margin-top:30px;padding-top:14px;border-top:1px dashed var(--line2);display:flex;justify-content:space-between;gap:10px;flex-wrap:wrap;font-family:var(--mono);font-size:11px;color:var(--muted2);letter-spacing:.08em}.footer a{color:var(--bert2);text-decoration:none} p a{color:var(--bert2)} code{font-size:12px;color:var(--bert2);background:rgba(25,199,255,.08);padding:1px 6px;border-radius:5px;border:1px solid rgba(25,199,255,.18)}
            @media (max-width:760px){.ttbl{display:block;overflow-x:auto}}
          </style>
        </head>
        <body>
          <div class="wrap">
            <div class="topbar">
              <div class="left">Kinetic Gain · Pharmacovigilance Signal Router</div>
              <div>synthetic safety signals · no patient-identifiable or sponsor-confidential data</div>
            </div>
            <main>
            <div class="{{{herorowClass}}}">
              <section class="hero">
                <div class="chiprow">
                  <span class="meta-chip">Biotech / diagnostics safety routing proof</span>
                  <span class="meta-chip">C# · patient-safety and regulatory workflows</span>
                </div>
                <h1>Safety signals, routing gaps, and review posture that stay operator-readable.</h1>
                <p>This control plane turns synthetic pharmacovigilance exports into one review surface: case completeness, seriousness assessment, MedDRA coding, follow-up closure, aggregate reporting evidence, and named signal actions before committee decisions harden around weak packets.</p>
                <div class="navrow">{{{navHtml}}}</div>
              </section>
              {{{asideHtml}}}
            </div>
            {{{body}}}
            </main>
            <div class="footer">
              <div>pharmacovigilance-signal-router · synthetic sample data only</div>
              <div><a href="https://github.com/mizcausevic-dev/pharmacovigilance-signal-router">Source on GitHub</a> · <a href="https://kineticgain.com/contact/">Contact Kinetic Gain</a> · <a href="https://www.linkedin.com/in/mirzacausevic/">LinkedIn</a> · <a href="https://kineticgain.com/">Kinetic Gain</a></div>
              <div>routes: / · /signal-lane · /case-routing · /safety-posture · /verification · /docs</div>
            </div>
          </div>
        </body>
        </html>
        """;
    }

    private static (string Href, string Label) Nav(string href, string label) => (href, label);
}
