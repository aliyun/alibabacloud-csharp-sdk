// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetLivyServerResponseBody : TeaModel {
        /// <summary>
        /// <para>The running status and configuration of the specified Livy server.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetLivyServerResponseBodyData Data { get; set; }
        public class GetLivyServerResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The JWT used to access the Livy server. This value may be empty if the server has not generated a token. The example is a fictitious token.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJleGFtcGxlIn0.example-signature</para>
            /// </summary>
            [NameInMap("accessToken")]
            [Validation(Required=false)]
            public string AccessToken { get; set; }

            /// <summary>
            /// <para>The identifier of the computing cluster that runs the Livy server. This value may be empty if the instance has not been started.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AT-120N</para>
            /// </summary>
            [NameInMap("cluster")]
            [Validation(Required=false)]
            public string Cluster { get; set; }

            /// <summary>
            /// <para>The configuration of the Livy server. The value is a JSON object string, where the key and value of each item are strings.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;livy.server.spark.total.capacity&quot;:&quot;50&quot;}</para>
            /// </summary>
            [NameInMap("config")]
            [Validation(Required=false)]
            public string Config { get; set; }

            /// <summary>
            /// <para>The reason recorded when the Livy server fails to run.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Livy server startup failed.</para>
            /// </summary>
            [NameInMap("errorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

            /// <summary>
            /// <para>The time when the Livy server was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-26T03:08:56Z</para>
            /// </summary>
            [NameInMap("gmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The time when the Livy server was last updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-26T03:10:27Z</para>
            /// </summary>
            [NameInMap("gmtModified")]
            [Validation(Required=false)]
            public string GmtModified { get; set; }

            /// <summary>
            /// <para>The ID of the MaxCompute instance that runs the Livy server. This value may be empty if the instance has not been started.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20261126030000000g001abcde</para>
            /// </summary>
            [NameInMap("instId")]
            [Validation(Required=false)]
            public string InstId { get; set; }

            /// <summary>
            /// <para>The name of the Livy server. The name is unique within the same user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>livy-demo</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The name of the MaxCompute project to which the Livy server belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>spark_demo_project</para>
            /// </summary>
            [NameInMap("projectName")]
            [Validation(Required=false)]
            public string ProjectName { get; set; }

            /// <summary>
            /// <para>The name of the MaxCompute computing quota used by the Livy server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>spark_demo_quota</para>
            /// </summary>
            [NameInMap("quotaNickName")]
            [Validation(Required=false)]
            public string QuotaNickName { get; set; }

            /// <summary>
            /// <para>The status of the Livy server. Valid values: Waiting (waiting to start), Starting (starting), Running (running), Restarting (restarting), Terminating (stopping), Terminated (stopped), and Failed (failed).</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The ID of the MaxCompute tenant to which the Livy server belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000000000000000</para>
            /// </summary>
            [NameInMap("tenantId")]
            [Validation(Required=false)]
            public string TenantId { get; set; }

            /// <summary>
            /// <para>The ID of the user to which the Livy server belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000000000000000</para>
            /// </summary>
            [NameInMap("userId")]
            [Validation(Required=false)]
            public string UserId { get; set; }

            /// <summary>
            /// <para>The account type of the user to which the Livy server belongs. A value of customer indicates an Alibaba Cloud account, sub indicates a RAM user, and AssumedRoleUser indicates an STS temporary identity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer</para>
            /// </summary>
            [NameInMap("userType")]
            [Validation(Required=false)]
            public string UserType { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the API request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Bad Request</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the API request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid request parameter.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the API request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>688003E1-D1B4-5468-957E-2FFB3AC8D79B</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
