// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class DescribeMultimodalModerationResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code, which is consistent with the HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public long? Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeMultimodalModerationResultResponseBodyData Data { get; set; }
        public class DescribeMultimodalModerationResultResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The comment moderation results.</para>
            /// </summary>
            [NameInMap("CommentDatas")]
            [Validation(Required=false)]
            public List<DescribeMultimodalModerationResultResponseBodyDataCommentDatas> CommentDatas { get; set; }
            public class DescribeMultimodalModerationResultResponseBodyDataCommentDatas : TeaModel {
                /// <summary>
                /// <para>The moderation results.</para>
                /// </summary>
                [NameInMap("CommentDatas")]
                [Validation(Required=false)]
                public List<DescribeMultimodalModerationResultResponseBodyDataCommentDatasCommentDatas> CommentDatas { get; set; }
                public class DescribeMultimodalModerationResultResponseBodyDataCommentDatasCommentDatas : TeaModel {
                    /// <summary>
                    /// <para>The comment moderation results.</para>
                    /// </summary>
                    [NameInMap("Results")]
                    [Validation(Required=false)]
                    public List<DescribeMultimodalModerationResultResponseBodyDataCommentDatasCommentDatasResults> Results { get; set; }
                    public class DescribeMultimodalModerationResultResponseBodyDataCommentDatasCommentDatasResults : TeaModel {
                        /// <summary>
                        /// <para>The description of the Label field.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Suspected to contain fireworks-related content</para>
                        /// </summary>
                        [NameInMap("Description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        /// <summary>
                        /// <para>The risk label.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>violent_explosion</para>
                        /// </summary>
                        [NameInMap("Label")]
                        [Validation(Required=false)]
                        public string Label { get; set; }

                    }

                }

                /// <summary>
                /// <para>The comment moderation results.</para>
                /// </summary>
                [NameInMap("Results")]
                [Validation(Required=false)]
                public List<DescribeMultimodalModerationResultResponseBodyDataCommentDatasResults> Results { get; set; }
                public class DescribeMultimodalModerationResultResponseBodyDataCommentDatasResults : TeaModel {
                    /// <summary>
                    /// <para>The description of the Label field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Suspected to contain fireworks-related content</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The risk label.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>violent_explosion</para>
                    /// </summary>
                    [NameInMap("Label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                }

            }

            /// <summary>
            /// <para>The value of the dataId parameter passed in the API request. If this parameter is not passed in the request, this field is not returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>data1234</para>
            /// </summary>
            [NameInMap("DataId")]
            [Validation(Required=false)]
            public string DataId { get; set; }

            /// <summary>
            /// <para>The main post moderation results.</para>
            /// </summary>
            [NameInMap("MainData")]
            [Validation(Required=false)]
            public DescribeMultimodalModerationResultResponseBodyDataMainData MainData { get; set; }
            public class DescribeMultimodalModerationResultResponseBodyDataMainData : TeaModel {
                /// <summary>
                /// <para>The main post moderation results.</para>
                /// </summary>
                [NameInMap("Results")]
                [Validation(Required=false)]
                public List<DescribeMultimodalModerationResultResponseBodyDataMainDataResults> Results { get; set; }
                public class DescribeMultimodalModerationResultResponseBodyDataMainDataResults : TeaModel {
                    /// <summary>
                    /// <para>The description of the Label field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Suspected to contain fireworks-related content</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The risk label.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>violent_explosion</para>
                    /// </summary>
                    [NameInMap("Label")]
                    [Validation(Required=false)]
                    public string Label { get; set; }

                }

            }

            /// <summary>
            /// <para>The ReqId field returned by the asynchronous moderation operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AAAAAA-BBBB-CCCCC-DDDD-EEEEEEEE****</para>
            /// </summary>
            [NameInMap("ReqId")]
            [Validation(Required=false)]
            public string ReqId { get; set; }

            /// <summary>
            /// <para>The risk level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>high</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

        }

        /// <summary>
        /// <para>The response message for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Msg")]
        [Validation(Required=false)]
        public string Msg { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAA-BBBB-CCCCC-DDDD-EEEEEEEE****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
