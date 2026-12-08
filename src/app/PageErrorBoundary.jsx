import { Component } from 'react';

export class PageErrorBoundary extends Component {
  state = { failed: false };

  static getDerivedStateFromError() {
    return { failed: true };
  }

  componentDidUpdate(previous) {
    if (this.state.failed && previous.resetKey !== this.props.resetKey) this.setState({ failed: false });
  }

  render() {
    if (!this.state.failed) return this.props.children;
    return (
      <div role="alert" className="grid min-h-[60svh] place-items-center px-6 text-center">
        <div>
          <p className="font-display text-2xl text-cream">Faqja nuk u ngarkua.</p>
          <p className="mt-2 text-sm text-cream/60">Kontrollo lidhjen me internetin dhe provo përsëri.</p>
          <button
            type="button"
            onClick={() => window.location.reload()}
            className="mt-6 min-h-10 rounded-[10px] bg-cream px-5 text-sm font-semibold text-charcoal hover:bg-cream/90"
          >
            Rifresko faqen
          </button>
        </div>
      </div>
    );
  }
}
