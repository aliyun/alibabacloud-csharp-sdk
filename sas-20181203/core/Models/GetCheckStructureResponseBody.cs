// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetCheckStructureResponseBody : TeaModel {
        /// <summary>
        /// <para>The structure information of the cloud configuration check items.</para>
        /// </summary>
        [NameInMap("CheckStructureResponse")]
        [Validation(Required=false)]
        public List<GetCheckStructureResponseBodyCheckStructureResponse> CheckStructureResponse { get; set; }
        public class GetCheckStructureResponseBodyCheckStructureResponse : TeaModel {
            /// <summary>
            /// <para>The business type of the cloud configuration check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>RISK: Security risk</para>
            /// </description></item>
            /// <item><description><para>IDENTITY_PERMISSION: Identity and permission management (CIEM)</para>
            /// </description></item>
            /// <item><description><para>COMPLIANCE: Security compliance</para>
            /// </description></item>
            /// <item><description><para>KSPM: Kubernetes configuration management (KSPM)</para>
            /// </description></item>
            /// <item><description><para>AISPM: AI configuration management (AISPM)</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RISK</para>
            /// </summary>
            [NameInMap("StandardType")]
            [Validation(Required=false)]
            public string StandardType { get; set; }

            /// <summary>
            /// <para>The structure information of the check items under the business type of the cloud configuration check item.</para>
            /// </summary>
            [NameInMap("Standards")]
            [Validation(Required=false)]
            public List<GetCheckStructureResponseBodyCheckStructureResponseStandards> Standards { get; set; }
            public class GetCheckStructureResponseBodyCheckStructureResponseStandards : TeaModel {
                /// <summary>
                /// <para>The ID of the cloud configuration check item standard.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The standard of the cloud configuration check item.</para>
                /// </summary>
                [NameInMap("Requirements")]
                [Validation(Required=false)]
                public List<GetCheckStructureResponseBodyCheckStructureResponseStandardsRequirements> Requirements { get; set; }
                public class GetCheckStructureResponseBodyCheckStructureResponseStandardsRequirements : TeaModel {
                    /// <summary>
                    /// <para>The ID of the check item requirement.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>46</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The check item sections.</para>
                    /// </summary>
                    [NameInMap("Sections")]
                    [Validation(Required=false)]
                    public List<GetCheckStructureResponseBodyCheckStructureResponseStandardsRequirementsSections> Sections { get; set; }
                    public class GetCheckStructureResponseBodyCheckStructureResponseStandardsRequirementsSections : TeaModel {
                        /// <summary>
                        /// <para>The ID of the check item section.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>177</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public long? Id { get; set; }

                        /// <summary>
                        /// <para>The name of the check item section.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Access Control</para>
                        /// </summary>
                        [NameInMap("ShowName")]
                        [Validation(Required=false)]
                        public string ShowName { get; set; }

                    }

                    /// <summary>
                    /// <para>The name of the check item requirement.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Networking</para>
                    /// </summary>
                    [NameInMap("ShowName")]
                    [Validation(Required=false)]
                    public string ShowName { get; set; }

                    /// <summary>
                    /// <para>The total number of check items under the check item requirement.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>36</para>
                    /// </summary>
                    [NameInMap("TotalCheckCount")]
                    [Validation(Required=false)]
                    public int? TotalCheckCount { get; set; }

                }

                /// <summary>
                /// <para>The name of the cloud configuration check item standard.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Alibaba Cloud best security practices</para>
                /// </summary>
                [NameInMap("ShowName")]
                [Validation(Required=false)]
                public string ShowName { get; set; }

                /// <summary>
                /// <para>The business type corresponding to the cloud configuration check item standard. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>RISK: Security risk</para>
                /// </description></item>
                /// <item><description><para>IDENTITY_PERMISSION: Identity and permission management (CIEM)</para>
                /// </description></item>
                /// <item><description><para>COMPLIANCE: Security compliance</para>
                /// </description></item>
                /// <item><description><para>KSPM: Kubernetes configuration management (KSPM)</para>
                /// </description></item>
                /// <item><description><para>AISPM: AI configuration management (AISPM)</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>IDENTITY_PERMISSION</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request, which is a unique identifier generated by Alibaba Cloud for the request. You can use this ID to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>379a9b8f-107b-4630-9e95-2299a1ea****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
