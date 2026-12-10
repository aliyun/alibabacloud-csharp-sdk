// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetSQLJobDiagnosisResponseBody : TeaModel {
        /// <summary>
        /// <para>The diagnostic results of the SQL job.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetSQLJobDiagnosisResponseBodyData Data { get; set; }
        public class GetSQLJobDiagnosisResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the diagnosed job instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20250101000000000g0000000001</para>
            /// </summary>
            [NameInMap("instanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The real-time diagnostic task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5f6db3ed-0331-30a1-b657-b64621d1eb15</para>
            /// </summary>
            [NameInMap("jobInsightId")]
            [Validation(Required=false)]
            public string JobInsightId { get; set; }

            /// <summary>
            /// <para>The name of the project to which the diagnosed job belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo_project</para>
            /// </summary>
            [NameInMap("projectName")]
            [Validation(Required=false)]
            public string ProjectName { get; set; }

            /// <summary>
            /// <para>The list of results for job diagnostic scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("sceneResults")]
            [Validation(Required=false)]
            public List<GetSQLJobDiagnosisResponseBodyDataSceneResults> SceneResults { get; set; }
            public class GetSQLJobDiagnosisResponseBodyDataSceneResults : TeaModel {
                /// <summary>
                /// <para>The detailed diagnostic description for the current scenario.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The column example_column cannot be parsed. Check whether the column exists and whether the column name in the query statement is correct</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The parameters of the diagnostic scenario. The key is the parameter name of the description template, and the value is the text used for display.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{}</para>
                /// </summary>
                [NameInMap("params")]
                [Validation(Required=false)]
                public Dictionary<string, string> Params { get; set; }

                /// <summary>
                /// <para>The display name of the diagnostic scenario.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Syntax parsing exception</para>
                /// </summary>
                [NameInMap("scene")]
                [Validation(Required=false)]
                public string Scene { get; set; }

                /// <summary>
                /// <para>The identifier of the job diagnostic scenario.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SemanticAnalysisException</para>
                /// </summary>
                [NameInMap("sceneTag")]
                [Validation(Required=false)]
                public string SceneTag { get; set; }

                /// <summary>
                /// <para>The summary of the diagnostic results for the current scenario.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ODPS-0130071: Semantic analysis exception - column example_column cannot be resolved</para>
                /// </summary>
                [NameInMap("summary")]
                [Validation(Required=false)]
                public string Summary { get; set; }

                /// <summary>
                /// <para>The type of the diagnostic scenario, such as WARNING or ERROR.</para>
                /// 
                /// <b>Example:</b>
                /// <para>WARNING</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The error code. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NO_PERMISSION</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code in the response body. This parameter is empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4C10A9B2-301D-4D8F-A772-7EC99C000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
