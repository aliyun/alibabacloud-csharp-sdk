// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetValidDeductInstancesResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetValidDeductInstancesResponseBodyData Data { get; set; }
        public class GetValidDeductInstancesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether the user is eligible for a trial. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: eligible</description></item>
            /// <item><description><b>false</b>: not eligible</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CanTry")]
            [Validation(Required=false)]
            public bool? CanTry { get; set; }

            /// <summary>
            /// <para>The list of resource plan usage details.</para>
            /// </summary>
            [NameInMap("DeductPackageList")]
            [Validation(Required=false)]
            public List<GetValidDeductInstancesResponseBodyDataDeductPackageList> DeductPackageList { get; set; }
            public class GetValidDeductInstancesResponseBodyDataDeductPackageList : TeaModel {
                /// <summary>
                /// <para>The number of consumed quotas in the current metering cycle.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("CurrentPeriodUsed")]
                [Validation(Required=false)]
                public long? CurrentPeriodUsed { get; set; }

                /// <summary>
                /// <para>The end timestamp. The value is a UNIX timestamp. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1737734400000</para>
                /// </summary>
                [NameInMap("EndTime")]
                [Validation(Required=false)]
                public long? EndTime { get; set; }

                /// <summary>
                /// <para>The total quota of the resource plan.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000</para>
                /// </summary>
                [NameInMap("InitCapacity")]
                [Validation(Required=false)]
                public double? InitCapacity { get; set; }

                /// <summary>
                /// <para>The instance ID of the resource plan.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sas_**_dp_cn-2***</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The code of the module. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>POST_HOST</b>: host and container protection</description></item>
                /// <item><description><b>CSPM</b>: cloud service configuration check</description></item>
                /// <item><description><b>VUL</b>: vulnerability scanning</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>POST_HOST</para>
                /// </summary>
                [NameInMap("Module")]
                [Validation(Required=false)]
                public string Module { get; set; }

                /// <summary>
                /// <para>The number of consumed quotas up to the previous billing cycle.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("PeriodCapacity")]
                [Validation(Required=false)]
                public double? PeriodCapacity { get; set; }

                /// <summary>
                /// <para>The start timestamp. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1737734400000</para>
                /// </summary>
                [NameInMap("StartTime")]
                [Validation(Required=false)]
                public long? StartTime { get; set; }

                /// <summary>
                /// <para>The status of the resource plan. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>valid</b>: valid</description></item>
                /// <item><description><b>invalid</b>: invalid</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Available</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The trial version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("TrialVersion")]
            [Validation(Required=false)]
            public int? TrialVersion { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6D56A5C4-9C78-5EB1-9246-60B7FAECA1D5</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
