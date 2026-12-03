;; Configure AutoCAD 2026 revision cloud layer and DIMSCALE arc scaling
(defun c:SETUPREVCLOUD ( / )
  (setvar "REVCLOUDLAYER" "A-ANNO-REVC")
  (setvar "REVCLOUDSCALEMODE" 1)
  (princ "\nRevision cloud layer set to A-ANNO-REVC (scale mode: DIMSCALE).")
  (princ)
)
