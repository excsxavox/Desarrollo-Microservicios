namespace InventoryManagement.Common.Constants
{
    /// <summary>
    /// Constantes para gestión de carga de trabajo.
    /// Centraliza valores mágicos para mejorar mantenibilidad.
    /// </summary>
    public static class WorkloadConstants
    {
        /// <summary>
        /// Configuración de horas de trabajo.
        /// </summary>
        public static class WorkHours
        {
            /// <summary>
            /// Horas máximas estándar por usuario por semana.
            /// </summary>
            public const decimal DefaultMaxWorkHours = 40.0m;

            /// <summary>
            /// Horas mínimas requeridas para considerar trabajo.
            /// </summary>
            public const decimal MinimumWorkHours = 1.0m;

            /// <summary>
            /// Horas máximas absolutas permitidas.
            /// </summary>
            public const decimal AbsoluteMaxWorkHours = 80.0m;

            /// <summary>
            /// Horas promedio estimadas por ítem de trabajo.
            /// </summary>
            public const decimal AverageHoursPerItem = 4.0m;
        }

        /// <summary>
        /// Umbrales de saturación y capacidad.
        /// </summary>
        public static class SaturationThresholds
        {
            /// <summary>
            /// Umbral para considerar carga baja (70%).
            /// </summary>
            public const decimal LowWorkloadThreshold = 0.7m;

            /// <summary>
            /// Umbral para considerar disponibilidad limitada (80%).
            /// </summary>
            public const decimal LimitedAvailabilityThreshold = 0.8m;

            /// <summary>
            /// Umbral para considerar carga normal (90%).
            /// </summary>
            public const decimal NormalWorkloadThreshold = 0.9m;

            /// <summary>
            /// Umbral para considerar usuario saturado (90%).
            /// </summary>
            public const decimal SaturationThreshold = 0.9m;

            /// <summary>
            /// Umbral para considerar asignación segura (95%).
            /// </summary>
            public const decimal SafeAssignmentThreshold = 0.95m;

            /// <summary>
            /// Umbral para considerar sobrecarga (110%).
            /// </summary>
            public const decimal OverloadThreshold = 1.1m;

            /// <summary>
            /// Umbral para considerar crítico (150%).
            /// </summary>
            public const decimal CriticalThreshold = 1.5m;
        }

        /// <summary>
        /// Configuración de días y fechas.
        /// </summary>
        public static class DateThresholds
        {
            /// <summary>
            /// Días por defecto para considerar ítem próximo a vencer.
            /// </summary>
            public const int DefaultNearDueDays = 3;

            /// <summary>
            /// Días máximos para búsqueda de ítems próximos a vencer.
            /// </summary>
            public const int MaxNearDueDays = 30;

            /// <summary>
            /// Días para considerar ítem crítico por fecha.
            /// </summary>
            public const int CriticalDueDays = 1;

            /// <summary>
            /// Días para considerar ítem de alta prioridad.
            /// </summary>
            public const int HighPriorityDueDays = 2;

            /// <summary>
            /// Días para considerar ítem de prioridad media.
            /// </summary>
            public const int MediumPriorityDueDays = 5;
        }

        /// <summary>
        /// Límites para consultas y resultados.
        /// </summary>
        public static class QueryLimits
        {
            /// <summary>
            /// Número máximo de resultados por defecto.
            /// </summary>
            public const int DefaultMaxResults = 50;

            /// <summary>
            /// Número máximo absoluto de resultados.
            /// </summary>
            public const int AbsoluteMaxResults = 200;

            /// <summary>
            /// Número mínimo de resultados.
            /// </summary>
            public const int MinResults = 1;

            /// <summary>
            /// Número máximo de usuarios para evaluación.
            /// </summary>
            public const int MaxUsersForEvaluation = 100;
        }

        /// <summary>
        /// Configuración de prioridades.
        /// </summary>
        public static class Priorities
        {
            /// <summary>
            /// Prioridad mínima válida.
            /// </summary>
            public const int MinPriority = 1;

            /// <summary>
            /// Prioridad máxima válida.
            /// </summary>
            public const int MaxPriority = 10;

            /// <summary>
            /// Prioridad por defecto.
            /// </summary>
            public const int DefaultPriority = 5;

            /// <summary>
            /// Umbral para considerar alta prioridad.
            /// </summary>
            public const int HighPriorityThreshold = 8;

            /// <summary>
            /// Umbral para considerar prioridad media.
            /// </summary>
            public const int MediumPriorityThreshold = 6;

            /// <summary>
            /// Umbral para considerar baja prioridad.
            /// </summary>
            public const int LowPriorityThreshold = 4;
        }

        /// <summary>
        /// Configuración de ponderaciones para algoritmos.
        /// </summary>
        public static class Weights
        {
            /// <summary>
            /// Peso de urgencia en cálculo de score (40%).
            /// </summary>
            public const double UrgencyWeight = 0.4;

            /// <summary>
            /// Peso de tiempo en cálculo de score (35%).
            /// </summary>
            public const double TimeWeight = 0.35;

            /// <summary>
            /// Peso de relevancia en cálculo de score (25%).
            /// </summary>
            public const double RelevanceWeight = 0.25;
        }

        /// <summary>
        /// Scores predefinidos para diferentes niveles.
        /// </summary>
        public static class Scores
        {
            /// <summary>
            /// Score máximo posible.
            /// </summary>
            public const double MaxScore = 100.0;

            /// <summary>
            /// Score para ítems vencidos.
            /// </summary>
            public const double OverdueScore = 100.0;

            /// <summary>
            /// Score para ítems que vencen mañana.
            /// </summary>
            public const double DueTomorrowScore = 90.0;

            /// <summary>
            /// Score para ítems que vencen en 3 días.
            /// </summary>
            public const double DueIn3DaysScore = 70.0;

            /// <summary>
            /// Score para ítems que vencen en una semana.
            /// </summary>
            public const double DueInWeekScore = 50.0;

            /// <summary>
            /// Score por defecto para ítems sin fecha.
            /// </summary>
            public const double DefaultTimeScore = 10.0;
        }

        /// <summary>
        /// Configuración de eficiencia del sistema.
        /// </summary>
        public static class SystemEfficiency
        {
            /// <summary>
            /// Eficiencia objetivo del sistema (80%).
            /// </summary>
            public const decimal TargetEfficiency = 0.8m;

            /// <summary>
            /// Eficiencia mínima aceptable (60%).
            /// </summary>
            public const decimal MinAcceptableEfficiency = 0.6m;

            /// <summary>
            /// Eficiencia óptima del sistema (85%).
            /// </summary>
            public const decimal OptimalEfficiency = 0.85m;

            /// <summary>
            /// Porcentaje máximo de usuarios saturados aceptable (30%).
            /// </summary>
            public const decimal MaxAcceptableSaturatedUsers = 0.3m;
        }
    }
}
