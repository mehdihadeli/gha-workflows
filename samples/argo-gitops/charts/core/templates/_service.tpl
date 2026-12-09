{{- define "core.service" -}}
apiVersion: v1
kind: Service
metadata:
  name: {{ .Chart.Name }}
  namespace: {{ .Values.namespace | required "namespace is required" }}
  labels:
    {{- include "core.labels" . | nindent 4 }}
spec:
  selector:
    {{- include "core.selectorLabels" . | nindent 4 }}
  ports:
    - name: http
      port: 80
      targetPort: http
{{- end -}}
