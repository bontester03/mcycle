import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-how-it-works',
  standalone: true,
  imports: [RouterLink],
  template: `
    <div class="d-flex align-items-center mb-3">
      <a routerLink="/dashboard" class="btn btn-sm btn-outline-secondary me-2" aria-label="Back">
        <i class="bi bi-chevron-left"></i>
      </a>
      <h1 class="h4 mb-0">How it works</h1>
    </div>

    <div class="cc-card p-4 mb-3">
      <p class="mb-0">
        CycleCare turns the periods and daily entries you log into a few simple
        predictions: your <strong>current cycle day</strong>, your
        <strong>next period</strong>, your <strong>estimated ovulation</strong> and
        your <strong>fertile window</strong>. The calculations are
        <em>calendar-based</em> and grounded in published research rather than the
        old "every cycle is 28 days, ovulation on day 14" rule of thumb.
      </p>
    </div>

    <!-- Steps -->
    <div class="cc-card p-4 mb-3">
      <h2 class="h6 text-uppercase text-muted mb-3">The calculation, step by step</h2>

      <div class="d-flex mb-3">
        <div class="me-3"><span class="badge rounded-pill text-bg-light">1</span></div>
        <div>
          <div class="fw-semibold">Your average cycle length</div>
          <p class="text-muted small mb-0">
            We take the gaps between your last 6 period start dates and average them.
            Until you have logged at least two cycles, we use the average you set when
            you registered.
          </p>
        </div>
      </div>

      <div class="d-flex mb-3">
        <div class="me-3"><span class="badge rounded-pill text-bg-light">2</span></div>
        <div>
          <div class="fw-semibold">Next period — as a range, not a single day</div>
          <p class="text-muted small mb-0">
            The predicted date is your last period start plus your average cycle length.
            We also show a <strong>likely range</strong> of ± one standard deviation of
            <em>your own</em> cycle lengths, so an irregular cycle gives a wider window
            instead of false precision.
          </p>
        </div>
      </div>

      <div class="d-flex mb-3">
        <div class="me-3"><span class="badge rounded-pill text-bg-light">3</span></div>
        <div>
          <div class="fw-semibold">Ovulation — about 12 days before your next period</div>
          <p class="text-muted small mb-0">
            Ovulation is estimated as <code>next period − luteal phase</code>. We use a
            <strong>cycle-length-adjusted luteal phase of around 12.4 days</strong> (not
            the textbook 14). A large real-world study found the luteal phase averages
            ~12.4 days, is the <em>stable</em> part of the cycle, and is slightly longer
            for longer cycles — so estimating it this way puts ovulation a little
            <em>later</em> and closer to reality.
          </p>
        </div>
      </div>

      <div class="d-flex">
        <div class="me-3"><span class="badge rounded-pill text-bg-light">4</span></div>
        <div>
          <div class="fw-semibold">Fertile window — the 6 days ending on ovulation</div>
          <p class="text-muted small mb-0">
            Sperm can survive several days but the egg only ~24 hours, so the fertile
            window is the <strong>6 days ending on ovulation day</strong> (the 5 days
            before, plus ovulation day itself). Conception is most likely on ovulation
            day — we mark that as your <strong>peak fertility</strong> day.
          </p>
        </div>
      </div>
    </div>

    <!-- Quick reference table -->
    <div class="cc-card p-4 mb-3">
      <h2 class="h6 text-uppercase text-muted mb-3">At a glance</h2>
      <div class="table-responsive">
        <table class="table table-sm align-middle mb-0">
          <thead>
            <tr><th>Value</th><th>How it's worked out</th></tr>
          </thead>
          <tbody>
            <tr><td>Cycle day</td><td>Days since your last period start</td></tr>
            <tr><td>Next period</td><td>Last start + average cycle length (± your variability)</td></tr>
            <tr><td>Ovulation</td><td>Next period − ~12-day luteal phase</td></tr>
            <tr><td>Fertile window</td><td>6 days ending on ovulation day</td></tr>
            <tr><td>Peak fertility</td><td>Ovulation day</td></tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Evidence -->
    <div class="cc-card p-4 mb-3">
      <h2 class="h6 text-uppercase text-muted mb-3">The research behind it</h2>
      <ul class="small ps-3 mb-0">
        <li class="mb-2">
          Wilcox AJ, Weinberg CR, Baird DD. <em>Timing of sexual intercourse in relation
          to ovulation.</em> N Engl J Med. 1995;333(23):1517–21.
          <a href="https://www.nejm.org/doi/full/10.1056/NEJM199512073332301" target="_blank" rel="noopener">View</a>
          — established the 6-day fertile window ending on ovulation day.
        </li>
        <li class="mb-2">
          Wilcox AJ, Dunson D, Baird DD. <em>The timing of the "fertile window" in the
          menstrual cycle.</em> BMJ. 2000;321:1259.
          <a href="https://pubmed.ncbi.nlm.nih.gov/11082086/" target="_blank" rel="noopener">View</a>
          — day-specific estimates of the fertile window.
        </li>
        <li>
          Bull JR, et al. <em>Real-world menstrual cycle characteristics of more than
          600,000 menstrual cycles.</em> npj Digit Med. 2019;2:83.
          <a href="https://www.nature.com/articles/s41746-019-0152-7" target="_blank" rel="noopener">View</a>
          — mean luteal phase ≈ 12.4 days and its stability.
        </li>
      </ul>
    </div>

    <!-- Disclaimer -->
    <div class="cc-card p-4 border border-warning-subtle">
      <h2 class="h6 text-warning-emphasis mb-2"><i class="bi bi-info-circle me-1"></i>Important</h2>
      <p class="text-muted small mb-0">
        These predictions are <strong>estimates</strong>. They assume reasonably regular
        cycles and do <strong>not</strong> use basal body temperature, LH (ovulation)
        tests, or cervical-mucus signs, which you would need for greater accuracy.
        CycleCare is <strong>not medical advice</strong> and should not be relied on for
        contraception or diagnosis. If something seems off about your cycle, talk to a
        healthcare professional.
      </p>
    </div>
  `
})
export class HowItWorksComponent {}
