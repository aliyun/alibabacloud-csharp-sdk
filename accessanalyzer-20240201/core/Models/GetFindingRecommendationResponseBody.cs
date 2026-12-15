// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class GetFindingRecommendationResponseBody : TeaModel {
        /// <summary>
        /// <para>The time when the recommendation was completed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-03-01T10:00:05Z16Z</para>
        /// </summary>
        [NameInMap("CompletedTime")]
        [Validation(Required=false)]
        public string CompletedTime { get; set; }

        /// <summary>
        /// <para>The error message of the recommendation fault.</para>
        /// </summary>
        [NameInMap("Error")]
        [Validation(Required=false)]
        public GetFindingRecommendationResponseBodyError Error { get; set; }
        public class GetFindingRecommendationResponseBodyError : TeaModel {
            /// <summary>
            /// <para>The error code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>InternalError</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The request processing has failed due to some unknown error.</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

        }

        /// <summary>
        /// <para>The pagination token. This value is returned when more steps are available and can be used in the next request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpbmRleCI6IjIifQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The type of the recommendation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OverPrivilegedRecommendation</para>
        /// </summary>
        [NameInMap("RecommendationType")]
        [Validation(Required=false)]
        public string RecommendationType { get; set; }

        /// <summary>
        /// <para>The list of recommended steps.</para>
        /// </summary>
        [NameInMap("RecommendedSteps")]
        [Validation(Required=false)]
        public List<GetFindingRecommendationResponseBodyRecommendedSteps> RecommendedSteps { get; set; }
        public class GetFindingRecommendationResponseBodyRecommendedSteps : TeaModel {
            /// <summary>
            /// <para>The details of the recommended step for over-privileged access.</para>
            /// </summary>
            [NameInMap("OverPrivilegedRecommendedStep")]
            [Validation(Required=false)]
            public GetFindingRecommendationResponseBodyRecommendedStepsOverPrivilegedRecommendedStep OverPrivilegedRecommendedStep { get; set; }
            public class GetFindingRecommendationResponseBodyRecommendedStepsOverPrivilegedRecommendedStep : TeaModel {
                /// <summary>
                /// <para>The ARN of the currently attached policy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>acs:ram::system:policy/AliyunOSSFullAccess</para>
                /// </summary>
                [NameInMap("PolicyArn")]
                [Validation(Required=false)]
                public string PolicyArn { get; set; }

                /// <summary>
                /// <para>The list of authorization scopes for the current policy.</para>
                /// </summary>
                [NameInMap("PolicyAttachedScopes")]
                [Validation(Required=false)]
                public List<string> PolicyAttachedScopes { get; set; }

                /// <summary>
                /// <para>The time when the policy was last modified. The time is in ISO 8601 format and in UTC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2022-01-01T00:00:00Z</para>
                /// </summary>
                [NameInMap("PolicyUpdateTime")]
                [Validation(Required=false)]
                public string PolicyUpdateTime { get; set; }

                /// <summary>
                /// <para>The recommended action. Valid values: DETACH_POLICY, ATTACH_POLICY.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DETACH_POLICY</para>
                /// </summary>
                [NameInMap("RecommendedAction")]
                [Validation(Required=false)]
                public string RecommendedAction { get; set; }

                /// <summary>
                /// <para>The ARN of the recommended access policy to grant.</para>
                /// 
                /// <b>Example:</b>
                /// <para>acs:ram::1234567890:policy/RecommendedPolicy</para>
                /// </summary>
                [NameInMap("RecommendedPolicyArn")]
                [Validation(Required=false)]
                public string RecommendedPolicyArn { get; set; }

                /// <summary>
                /// <para>The list of authorization scopes for the recommended new policy.</para>
                /// </summary>
                [NameInMap("RecommendedPolicyAttachedScopes")]
                [Validation(Required=false)]
                public List<string> RecommendedPolicyAttachedScopes { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-E5F6-7890-ABCD-EF1234567890</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ARN of the resource analyzed in the finding.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890:user/testuser</para>
        /// </summary>
        [NameInMap("ResourceArn")]
        [Validation(Required=false)]
        public string ResourceArn { get; set; }

        /// <summary>
        /// <para>The time when the recommendation was generated. The time is in ISO 8601 format and in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-03-01T10:00:00Z</para>
        /// </summary>
        [NameInMap("StartedTime")]
        [Validation(Required=false)]
        public string StartedTime { get; set; }

        /// <summary>
        /// <para>The current status of the governance recommendation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCEEDED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
