// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.PaiStudio20220112.Models
{
    public class GetQuotaWorkloadDiagnosisResponseBody : TeaModel {
        /// <summary>
        /// <para>The diagnostic information.</para>
        /// </summary>
        [NameInMap("Diagnosis")]
        [Validation(Required=false)]
        public GetQuotaWorkloadDiagnosisResponseBodyDiagnosis Diagnosis { get; set; }
        public class GetQuotaWorkloadDiagnosisResponseBodyDiagnosis : TeaModel {
            /// <summary>
            /// <para>The resource diagnostic information.</para>
            /// </summary>
            [NameInMap("ResourceDiagnosis")]
            [Validation(Required=false)]
            public GetQuotaWorkloadDiagnosisResponseBodyDiagnosisResourceDiagnosis ResourceDiagnosis { get; set; }
            public class GetQuotaWorkloadDiagnosisResponseBodyDiagnosisResourceDiagnosis : TeaModel {
                [NameInMap("AncestorQuotaLimit")]
                [Validation(Required=false)]
                public ResourceDiagnosisDetail AncestorQuotaLimit { get; set; }

                [NameInMap("QueueStrategyLimit")]
                [Validation(Required=false)]
                public ResourceDiagnosisDetail QueueStrategyLimit { get; set; }

                [NameInMap("SelfQuotaLimit")]
                [Validation(Required=false)]
                public ResourceDiagnosisDetail SelfQuotaLimit { get; set; }

                [NameInMap("UserLimit")]
                [Validation(Required=false)]
                public ResourceDiagnosisDetail UserLimit { get; set; }

            }

            [NameInMap("SchedulingDiagnosis")]
            [Validation(Required=false)]
            public GetQuotaWorkloadDiagnosisResponseBodyDiagnosisSchedulingDiagnosis SchedulingDiagnosis { get; set; }
            public class GetQuotaWorkloadDiagnosisResponseBodyDiagnosisSchedulingDiagnosis : TeaModel {
                [NameInMap("AvailableNodeNames")]
                [Validation(Required=false)]
                public List<string> AvailableNodeNames { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("SchedulableNum")]
                [Validation(Required=false)]
                public int? SchedulableNum { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("TaskNum")]
                [Validation(Required=false)]
                public int? TaskNum { get; set; }

                [NameInMap("TotalNodes")]
                [Validation(Required=false)]
                public List<NodeSnapshot> TotalNodes { get; set; }

                [NameInMap("UnschedulableNodes")]
                [Validation(Required=false)]
                public List<UnschedulableNodeDetail> UnschedulableNodes { get; set; }

            }

            /// <summary>
            /// <para>The workload ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dlc123434555</para>
            /// </summary>
            [NameInMap("WorkloadId")]
            [Validation(Required=false)]
            public string WorkloadId { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>18D5A1C6-14B8-545E-8408-0A7DDB4C6B5E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The scheduling diagnostic information.</para>
        /// </summary>
        [NameInMap("SchedulingDiagnosis")]
        [Validation(Required=false)]
        public GetQuotaWorkloadDiagnosisResponseBodySchedulingDiagnosis SchedulingDiagnosis { get; set; }
        public class GetQuotaWorkloadDiagnosisResponseBodySchedulingDiagnosis : TeaModel {
            /// <summary>
            /// <para>The names of available nodes.</para>
            /// </summary>
            [NameInMap("AvailableNodeNames")]
            [Validation(Required=false)]
            public List<string> AvailableNodeNames { get; set; }

            /// <summary>
            /// <para>The number of schedulable instances.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SchedulableNum")]
            [Validation(Required=false)]
            public int? SchedulableNum { get; set; }

            /// <summary>
            /// <para>The number of instances.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("TaskNum")]
            [Validation(Required=false)]
            public int? TaskNum { get; set; }

            /// <summary>
            /// <para>The information about all nodes.</para>
            /// </summary>
            [NameInMap("TotalNodes")]
            [Validation(Required=false)]
            public List<NodeSnapshot> TotalNodes { get; set; }

            /// <summary>
            /// <para>The information about unschedulable nodes.</para>
            /// </summary>
            [NameInMap("UnschedulableNodes")]
            [Validation(Required=false)]
            public List<UnschedulableNodeDetail> UnschedulableNodes { get; set; }

        }

    }

}
