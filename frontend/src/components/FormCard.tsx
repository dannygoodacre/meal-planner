import { Card, CardAction, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { cn } from '@/utils';

import type { LucideIcon } from 'lucide-react';
import type { ReactNode } from 'react';

interface FormCardProps {
  icon: LucideIcon;
  title: ReactNode;
  description?: string;
  actions?: ReactNode;
  // Table-based forms (meals, plans) need the extra width.
  wide?: boolean;
  // Inside a dialog, which already supplies the surface and padding; leaves room for its close button.
  embedded?: boolean;
  children: ReactNode;
}

export default function FormCard({
  icon: Icon,
  title,
  description,
  actions,
  wide = false,
  embedded = false,
  children
}: FormCardProps) {
  return (
    <Card
      className={cn(
        'w-full mx-auto',
        wide ? 'max-w-5xl' : 'max-w-xl',
        embedded && 'rounded-none bg-transparent py-0 ring-0 overflow-visible'
      )}
    >
      <CardHeader className={cn(embedded && 'px-0 pr-8')}>
        <CardTitle className='flex items-center gap-2 text-2xl font-bold min-w-0'>
          <Icon className='h-6 w-6 text-primary shrink-0' />
          {title}
        </CardTitle>

        {description && <CardDescription>{description}</CardDescription>}

        {actions && <CardAction className='flex items-center gap-2'>{actions}</CardAction>}
      </CardHeader>

      <CardContent className={cn('space-y-4', embedded && 'px-0')}>{children}</CardContent>
    </Card>
  );
}
