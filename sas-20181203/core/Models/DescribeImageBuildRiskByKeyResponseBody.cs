// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeImageBuildRiskByKeyResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeImageBuildRiskByKeyResponseBodyData Data { get; set; }
        public class DescribeImageBuildRiskByKeyResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of build risks.</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<DescribeImageBuildRiskByKeyResponseBodyDataList> List { get; set; }
            public class DescribeImageBuildRiskByKeyResponseBodyDataList : TeaModel {
                /// <summary>
                /// <para>The remediation suggestion.</para>
                /// 
                /// <b>Example:</b>
                /// <para>do not use root user</para>
                /// </summary>
                [NameInMap("Advice")]
                [Validation(Required=false)]
                public string Advice { get; set; }

                /// <summary>
                /// <para>The description of the remediation suggestion for the build risk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>the root user has excessive permissions</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The build command of the image layer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user root</para>
                /// </summary>
                [NameInMap("LayerCmd")]
                [Validation(Required=false)]
                public string LayerCmd { get; set; }

                /// <summary>
                /// <para>The digest of the image layer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>6ec898e6274f942e0e4a053eff1c3119026a6704e56cff206b2cec71f636****</para>
                /// </summary>
                [NameInMap("LayerDigest")]
                [Validation(Required=false)]
                public string LayerDigest { get; set; }

                /// <summary>
                /// <para>The risk prompt.</para>
                /// 
                /// <b>Example:</b>
                /// <para>the root user has excessive permissions</para>
                /// </summary>
                [NameInMap("Promt")]
                [Validation(Required=false)]
                public string Promt { get; set; }

                /// <summary>
                /// <para>The key of the build risk rule category.</para>
                /// 
                /// <b>Example:</b>
                /// <para>other</para>
                /// </summary>
                [NameInMap("RiskClass")]
                [Validation(Required=false)]
                public string RiskClass { get; set; }

                /// <summary>
                /// <para>The name of the build risk rule category.</para>
                /// 
                /// <b>Example:</b>
                /// <para>other</para>
                /// </summary>
                [NameInMap("RiskClassName")]
                [Validation(Required=false)]
                public string RiskClassName { get; set; }

                /// <summary>
                /// <para>The key of the build risk rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>no_user</para>
                /// </summary>
                [NameInMap("RiskKey")]
                [Validation(Required=false)]
                public string RiskKey { get; set; }

                /// <summary>
                /// <para>The name of the build risk rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>no_user</para>
                /// </summary>
                [NameInMap("RiskKeyName")]
                [Validation(Required=false)]
                public string RiskKeyName { get; set; }

                /// <summary>
                /// <para>The risk level. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>high</b>: High.</description></item>
                /// <item><description><b>medium</b>: Medium.</description></item>
                /// <item><description><b>low</b>: Low.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>medium</para>
                /// </summary>
                [NameInMap("RiskLevel")]
                [Validation(Required=false)]
                public string RiskLevel { get; set; }

            }

            /// <summary>
            /// <para>The parameters for the paging query.</para>
            /// </summary>
            [NameInMap("PageInfo")]
            [Validation(Required=false)]
            public DescribeImageBuildRiskByKeyResponseBodyDataPageInfo PageInfo { get; set; }
            public class DescribeImageBuildRiskByKeyResponseBodyDataPageInfo : TeaModel {
                /// <summary>
                /// <para>The page number of the current page in a paging query. Default value: <b>1</b>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("CurrentPage")]
                [Validation(Required=false)]
                public int? CurrentPage { get; set; }

                /// <summary>
                /// <para>The maximum number of entries to return per page in a paging query. Default value: 20. If you do not specify this parameter, 20 entries are returned by default.</para>
                /// <remarks>
                /// <para>Specify a value for this parameter.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("PageSize")]
                [Validation(Required=false)]
                public int? PageSize { get; set; }

                /// <summary>
                /// <para>The total number of returned entries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>109</para>
                /// </summary>
                [NameInMap("TotalCount")]
                [Validation(Required=false)]
                public int? TotalCount { get; set; }

            }

        }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>52870893-48A7-5A9E-9E05-6253E5B6****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API call is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The API call is successful.</description></item>
        /// <item><description><b>false</b>: The API call fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
