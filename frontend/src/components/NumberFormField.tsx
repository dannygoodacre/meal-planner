import { useFormContext } from 'react-hook-form';

import NumberInput from '@/components/NumberInput';
import { FormControl, FormField, FormItem, FormLabel, FormMessage } from '@/components/ui/form';

import type { Control, FieldPath, FieldValues } from 'react-hook-form';

interface NumberFormFieldProps<T extends FieldValues> {
  control: Control<T>;
  name: FieldPath<T>;
  label: string;
  step?: number | string;
  disabled?: boolean;
  /** Dependent field to re-validate when this one changes, if it is touched or already has an error. */
  revalidates?: FieldPath<T>;
}

export default function NumberFormField<T extends FieldValues>({
  control,
  name,
  label,
  step,
  disabled = false,
  revalidates
}: NumberFormFieldProps<T>) {
  const { trigger, getFieldState } = useFormContext<T>();

  return (
    <FormField
      control={control}
      name={name}
      render={({ field }) => (
        <FormItem>
          <FormLabel>{label}</FormLabel>
          <FormControl>
            <NumberInput
              {...field}
              step={step}
              disabled={disabled}
              onChange={value => {
                field.onChange(value);

                if (revalidates) {
                  const { isTouched, error } = getFieldState(revalidates);
                  if (isTouched || error) {
                    void trigger(revalidates);
                  }
                }
              }}
            />
          </FormControl>
          <FormMessage />
        </FormItem>
      )}
    />
  );
}
