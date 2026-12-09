{{/*
Image reference. A promoted digest takes precedence over the tag.
*/}}
{{- define "core.image" -}}
{{- if .Values.image.digest -}}
{{- printf "%s@%s" .Values.image.repository .Values.image.digest -}}
{{- else -}}
{{- printf "%s:%s" .Values.image.repository (.Values.image.tag | default "latest") -}}
{{- end -}}
{{- end -}}

{{/*
Selector labels. Must stay stable: changing them recreates the Deployment.
*/}}
{{- define "core.selectorLabels" -}}
app.kubernetes.io/name: {{ .Chart.Name }}
{{- end -}}

{{/*
Common labels.
*/}}
{{- define "core.labels" -}}
{{ include "core.selectorLabels" . }}
app.kubernetes.io/instance: {{ .Release.Name }}
app.kubernetes.io/managed-by: {{ .Release.Service }}
{{- end -}}
