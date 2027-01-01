import { ArticlesSection } from '../components/ArticlesSection';
import { EligibilitySection } from '../components/EligibilitySection';
import { FAQSection } from '../components/FAQSection';
import { FinalCTASection } from '../components/FinalCTASection';
import { HeroSection } from '../components/HeroSection';
import { HospitalsSection } from '../components/HospitalsSection';
import { HowItWorksSection } from '../components/HowItWorksSection';

export function HomePage() {
  return (
    <>
      <HeroSection />
      <HowItWorksSection />
      <EligibilitySection />
      <HospitalsSection />
      <ArticlesSection />
      <FAQSection />
      <FinalCTASection />
    </>
  );
}
