import { useState } from 'react';
import { useDocumentTitle } from '../../companies/hooks/useDocumentTitle';
import { contact } from '../../home/content';
import { Container } from '../../home/components/ui/Container';
import {
  EMAIL_MAX,
  MESSAGE_MAX,
  NAME_MAX,
  SUBJECT_MAX,
  audiences,
  emptyContactForm,
  officeHours,
  validateContactForm,
} from '../content';

const controlClasses =
  'mt-1.5 min-h-12 w-full border border-charcoal/20 bg-white px-3 text-base text-charcoal outline-none transition-colors placeholder:text-charcoal/45 focus:border-burgundy focus:ring-2 focus:ring-burgundy/15 aria-invalid:border-2 aria-invalid:border-burgundy';

const labelClasses = 'text-sm font-semibold text-charcoal/85';

const linkClasses = 'text-cream underline decoration-cream/30 underline-offset-4 transition-colors hover:decoration-cream';

function FieldError({ id, message }) {
  if (!message) return null;
  return (
    <p id={id} role="alert" className="mt-1.5 text-sm font-semibold text-burgundy">
      {message}
    </p>
  );
}

function InfoBlock({ title, children }) {
  return (
    <div>
      <h2 className="text-sm font-semibold text-cream/60">{title}</h2>
      <div className="mt-1 text-lg text-cream">{children}</div>
    </div>
  );
}

export function ContactPage({ useCases }) {
  useDocumentTitle('Kontakti');
  const [values, setValues] = useState(emptyContactForm);
  const [errors, setErrors] = useState({});
  const [isSent, setIsSent] = useState(false);
  const [isSending, setIsSending] = useState(false);
  const [formError, setFormError] = useState('');

  const setValue = (name, value) => {
    setValues((current) => ({ ...current, [name]: value }));
    if (errors[name]) setErrors((current) => ({ ...current, [name]: undefined }));
  };

  const inputProps = (name) => ({
    id: `kontakt-${name}`,
    name,
    value: values[name],
    onChange: (event) => setValue(name, event.target.value),
    'aria-invalid': Boolean(errors[name]),
    'aria-describedby': errors[name] ? `kontakt-${name}-gabim` : undefined,
  });

  const handleSubmit = async (event) => {
    event.preventDefault();
    setFormError('');
    const nextErrors = validateContactForm(values);
    setErrors(nextErrors);
    if (Object.keys(nextErrors).length > 0) {
      const form = event.currentTarget;
      requestAnimationFrame(() => form.querySelector('[aria-invalid="true"]')?.focus());
      return;
    }

    setIsSending(true);
    try {
      await useCases.sendMessage(values);
      setIsSent(true);
    } catch (error) {
      setFormError(error.message || 'Mesazhi nuk u dërgua. Provo përsëri.');
    } finally {
      setIsSending(false);
    }
  };

  const reset = () => {
    setValues(emptyContactForm);
    setErrors({});
    setFormError('');
    setIsSent(false);
  };

  const messageLength = values.message.trim().length;

  return (
    <Container className="py-12 lg:py-16">
      <h1 className="text-center font-display text-4xl font-medium tracking-tight sm:text-5xl">Kontakti</h1>
      <p className="mx-auto mt-3 max-w-2xl text-center text-lg text-cream/75">
        Na shkruaj për pyetje rreth praktikave, llogarisë tënde ose bashkëpunimeve. Përgjigjen ta kthejmë me email.
      </p>

      <div className="mt-10 grid gap-10 border-t border-cream/10 pt-10 lg:grid-cols-12 lg:gap-12">
        <div className="space-y-7 lg:col-span-4">
          <InfoBlock title="Email">
            <a href={`mailto:${contact.email}`} className={linkClasses}>
              {contact.email}
            </a>
          </InfoBlock>
          <InfoBlock title="Telefon">
            <a href={`tel:${contact.phone.replaceAll(' ', '')}`} className={linkClasses}>
              {contact.phone}
            </a>
          </InfoBlock>
          <InfoBlock title="Adresa">{contact.city}</InfoBlock>
          <InfoBlock title="Orari">{officeHours}</InfoBlock>
        </div>

        {isSent ? (
          <div role="status" className="bg-cream p-6 text-charcoal sm:p-8 lg:col-span-8">
            <h2 className="font-display text-2xl font-medium">Mesazhi u dërgua.</h2>
            <p className="mt-2 max-w-lg leading-relaxed text-charcoal/75">
              Faleminderit, {values.name.trim().split(/\s+/)[0]}. Do të të përgjigjemi në{' '}
              <span className="font-semibold text-charcoal">{values.email.trim()}</span>.
            </p>
            <button
              type="button"
              onClick={reset}
              className="mt-6 cursor-pointer font-semibold text-charcoal underline underline-offset-4"
            >
              Dërgo një mesazh tjetër
            </button>
          </div>
        ) : (
          <form
            noValidate
            onSubmit={handleSubmit}
            aria-label="Forma e kontaktit"
            className="grid gap-5 bg-cream p-6 text-charcoal sm:p-8 md:grid-cols-2 lg:col-span-8"
          >
            <div>
              <label htmlFor="kontakt-name" className={labelClasses}>
                Emri dhe mbiemri
              </label>
              <input {...inputProps('name')} type="text" autoComplete="name" maxLength={NAME_MAX} className={controlClasses} />
              <FieldError id="kontakt-name-gabim" message={errors.name} />
            </div>

            <div>
              <label htmlFor="kontakt-email" className={labelClasses}>
                Email
              </label>
              <input {...inputProps('email')} type="email" autoComplete="email" maxLength={EMAIL_MAX} className={controlClasses} />
              <FieldError id="kontakt-email-gabim" message={errors.email} />
            </div>

            <div>
              <label htmlFor="kontakt-audience" className={labelClasses}>
                Na shkruan si
              </label>
              <select {...inputProps('audience')} className={`${controlClasses} [color-scheme:light]`}>
                {audiences.map((audience) => (
                  <option key={audience.value} value={audience.value}>
                    {audience.label}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label htmlFor="kontakt-subject" className={labelClasses}>
                Tema
              </label>
              <input {...inputProps('subject')} type="text" maxLength={SUBJECT_MAX} className={controlClasses} />
              <FieldError id="kontakt-subject-gabim" message={errors.subject} />
            </div>

            <div className="md:col-span-2">
              <div className="flex items-baseline justify-between gap-3">
                <label htmlFor="kontakt-message" className={labelClasses}>
                  Mesazhi
                </label>
                <span
                  className={`text-xs tabular-nums ${messageLength > MESSAGE_MAX ? 'font-semibold text-burgundy' : 'text-charcoal/55'}`}
                >
                  {messageLength}/{MESSAGE_MAX}
                </span>
              </div>
              <textarea {...inputProps('message')} rows={7} className={`${controlClasses} py-3 leading-relaxed`} />
              <FieldError id="kontakt-message-gabim" message={errors.message} />
            </div>

            <div className="md:col-span-2">
              {formError && (
                <p role="alert" className="mb-5 border-l-2 border-burgundy bg-burgundy/5 px-4 py-3 font-semibold text-burgundy">
                  {formError}
                </p>
              )}
              <button
                type="submit"
                disabled={isSending}
                className="inline-flex min-h-12 cursor-pointer items-center justify-center bg-charcoal px-6 py-3 font-semibold text-cream transition-colors hover:bg-navy disabled:cursor-wait disabled:opacity-70"
              >
                {isSending ? 'Po dërgohet…' : 'Dërgo mesazhin'}
              </button>
            </div>
          </form>
        )}
      </div>
    </Container>
  );
}
