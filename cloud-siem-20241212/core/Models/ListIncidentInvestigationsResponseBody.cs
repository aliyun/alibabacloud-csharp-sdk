// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class ListIncidentInvestigationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of AI investigation records for the current incident.</para>
        /// </summary>
        [NameInMap("IncidentInvestigations")]
        [Validation(Required=false)]
        public List<ListIncidentInvestigationsResponseBodyIncidentInvestigations> IncidentInvestigations { get; set; }
        public class ListIncidentInvestigationsResponseBodyIncidentInvestigations : TeaModel {
            /// <summary>
            /// <para>The name of the alert that triggered the current AI investigation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Webshell alert</para>
            /// </summary>
            [NameInMap("IncidentInvestigationAlertName")]
            [Validation(Required=false)]
            public string IncidentInvestigationAlertName { get; set; }

            /// <summary>
            /// <para>The evaluation conclusion provided by AI based on the investigation results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The existing evidence is insufficient to confirm whether the attack chain is complete. Supplement the associated logs for further analysis</para>
            /// </summary>
            [NameInMap("IncidentInvestigationConclusion")]
            [Validation(Required=false)]
            public string IncidentInvestigationConclusion { get; set; }

            /// <summary>
            /// <para>The display ID of the investigation report. You can pass this value as IncidentInvestigationDisplayId to the GetIncidentInvestigation operation to query the report details.</para>
            /// 
            /// <b>Example:</b>
            /// <para>755616bb5d63046c1e4f62ea872a****</para>
            /// </summary>
            [NameInMap("IncidentInvestigationDisplayId")]
            [Validation(Required=false)]
            public string IncidentInvestigationDisplayId { get; set; }

            /// <summary>
            /// <para>The end time of the AI investigation. The value is a UNIX timestamp in seconds. If the execution end time is not recorded, the last update time of the investigation record is used. If neither is available, the value is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1786195753</para>
            /// </summary>
            [NameInMap("IncidentInvestigationEndTime")]
            [Validation(Required=false)]
            public long? IncidentInvestigationEndTime { get; set; }

            /// <summary>
            /// <para>The unique identifier of the investigation report. You can pass this value as IncidentInvestigationId to the GetIncidentInvestigation operation to query the report details.</para>
            /// 
            /// <b>Example:</b>
            /// <para>951a6a0b-14c7-4332-ace6-bff21c******</para>
            /// </summary>
            [NameInMap("IncidentInvestigationId")]
            [Validation(Required=false)]
            public string IncidentInvestigationId { get; set; }

            /// <summary>
            /// <para>The start time of the AI investigation. The value is a UNIX timestamp in seconds. If the execution start time is not recorded, the creation time of the investigation record is used. If neither is available, the value is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1786195533</para>
            /// </summary>
            [NameInMap("IncidentInvestigationStartTime")]
            [Validation(Required=false)]
            public long? IncidentInvestigationStartTime { get; set; }

            /// <summary>
            /// <para>The evaluation category of the investigation report. Valid values: real_attack: real attack. blocked: blocked risk. false_positive: suspected false positive. insufficient_information_to_evaluate: insufficient information to evaluate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>insufficient_information_to_evaluate</para>
            /// </summary>
            [NameInMap("IncidentInvestigationStatus")]
            [Validation(Required=false)]
            public string IncidentInvestigationStatus { get; set; }

            /// <summary>
            /// <para>The summary of the investigation report, which outlines the incident clues and analysis results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>A suspicious file was detected, and the existing evidence is insufficient to confirm whether the attack was successful</para>
            /// </summary>
            [NameInMap("IncidentInvestigationSummary")]
            [Validation(Required=false)]
            public string IncidentInvestigationSummary { get; set; }

            /// <summary>
            /// <para>The unique identifier of the incident to which the investigation record belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>85ea4241-798f-4684-a876-65d4f0c3****</para>
            /// </summary>
            [NameInMap("IncidentUuid")]
            [Validation(Required=false)]
            public string IncidentUuid { get; set; }

        }

        /// <summary>
        /// <para>The reserved field for the number of entries per page. The current operation does not paginate based on this field, and the returned value may be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The reserved token for the next page. The current operation does not support pagination based on this token, and the returned value may be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAASLVeIxed4466E0LVmGkzwS6hJKd9DGVGMDRM6Lu****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4A15D31E-B38B-5F7F-8DC0-1C74408875AA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
