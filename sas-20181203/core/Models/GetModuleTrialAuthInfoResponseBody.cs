// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetModuleTrialAuthInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetModuleTrialAuthInfoResponseBodyData Data { get; set; }
        public class GetModuleTrialAuthInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether you are eligible for a trial. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Eligible.</description></item>
            /// <item><description><b>false</b>: Not eligible.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("CanTry")]
            [Validation(Required=false)]
            public bool? CanTry { get; set; }

            /// <summary>
            /// <para>The module code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>vulFix</b>: Vulnerability fixing.</description></item>
            /// <item><description><b>cloudSiem</b>: Threat detection and response.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>vulFix</para>
            /// </summary>
            [NameInMap("ModuleCode")]
            [Validation(Required=false)]
            public string ModuleCode { get; set; }

            /// <summary>
            /// <para>The trial records.</para>
            /// </summary>
            [NameInMap("TrialRecordList")]
            [Validation(Required=false)]
            public List<GetModuleTrialAuthInfoResponseBodyDataTrialRecordList> TrialRecordList { get; set; }
            public class GetModuleTrialAuthInfoResponseBodyDataTrialRecordList : TeaModel {
                /// <summary>
                /// <para>The authorization quota.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("AuthLimit")]
                [Validation(Required=false)]
                public long? AuthLimit { get; set; }

                /// <summary>
                /// <para>The list of authorization quotas. This parameter is valid only when ModuleCode is set to cloudSiem. The values indicate the log storage capacity (GB) and the log ingestion traffic (GB/day) for threat detection and response, respectively.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[100,1]</para>
                /// </summary>
                [NameInMap("AuthLimitList")]
                [Validation(Required=false)]
                public string AuthLimitList { get; set; }

                /// <summary>
                /// <para>The end time of the trial.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1679760000000</para>
                /// </summary>
                [NameInMap("GmtEnd")]
                [Validation(Required=false)]
                public long? GmtEnd { get; set; }

                /// <summary>
                /// <para>The start time of the trial.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1669824000000</para>
                /// </summary>
                [NameInMap("GmtStart")]
                [Validation(Required=false)]
                public long? GmtStart { get; set; }

                /// <summary>
                /// <para>The module code. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>vulFix</b>: Vulnerability fixing.</description></item>
                /// <item><description><b>cloudSiem</b>: Threat detection and response.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>vulFix</para>
                /// </summary>
                [NameInMap("ModuleCode")]
                [Validation(Required=false)]
                public string ModuleCode { get; set; }

                /// <summary>
                /// <para>The trial status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>1</b>: In trial.</description></item>
                /// <item><description><b>0</b>: Trial ended.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request. It is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F8B6F758-BCD4-597A-8A2C-DA5A552C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
