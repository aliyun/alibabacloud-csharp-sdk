// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetSparkSessionResponseBody : TeaModel {
        /// <summary>
        /// <para>The creation ticket and the retrieved Livy server and Spark session information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetSparkSessionResponseBodyData Data { get; set; }
        public class GetSparkSessionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The identifier of the computing cluster that runs the Livy server. This field may be empty if the instance has not been started.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AT-120N</para>
            /// </summary>
            [NameInMap("cluster")]
            [Validation(Required=false)]
            public string Cluster { get; set; }

            /// <summary>
            /// <para>The reason recorded when the creation fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Livy server startup failed.</para>
            /// </summary>
            [NameInMap("errorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

            /// <summary>
            /// <para>The time when the ticket was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-26T03:08:56Z</para>
            /// </summary>
            [NameInMap("gmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The time when the ticket was last updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-26T03:10:27Z</para>
            /// </summary>
            [NameInMap("gmtModified")]
            [Validation(Required=false)]
            public string GmtModified { get; set; }

            /// <summary>
            /// <para>The JSON Web Token (JWT) used to access the Livy server. This field may be empty if the server has not generated a token. The example shows a fictitious token.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJleGFtcGxlIn0.example-signature</para>
            /// </summary>
            [NameInMap("livyAccessToken")]
            [Validation(Required=false)]
            public string LivyAccessToken { get; set; }

            /// <summary>
            /// <para>The Livy server configuration. The value is a JSON object string in which both the key and value of each item are strings.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;livy.server.spark.total.capacity&quot;:&quot;50&quot;}</para>
            /// </summary>
            [NameInMap("livyConfig")]
            [Validation(Required=false)]
            public string LivyConfig { get; set; }

            /// <summary>
            /// <para>The ID of the MaxCompute instance that runs the Livy server. This field may be empty if the instance has not been started.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20261126030000000g001abcde</para>
            /// </summary>
            [NameInMap("livyInstId")]
            [Validation(Required=false)]
            public string LivyInstId { get; set; }

            /// <summary>
            /// <para>The name of the associated Livy server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>livy-demo</para>
            /// </summary>
            [NameInMap("livyName")]
            [Validation(Required=false)]
            public string LivyName { get; set; }

            /// <summary>
            /// <para>The name of the MaxCompute computing quota used by the Livy server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>spark_demo_quota</para>
            /// </summary>
            [NameInMap("livyQuotaNickName")]
            [Validation(Required=false)]
            public string LivyQuotaNickName { get; set; }

            /// <summary>
            /// <para>The status of the associated Livy server. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Waiting: Waiting to start.</description></item>
            /// <item><description>Starting: Starting.</description></item>
            /// <item><description>Running: Running.</description></item>
            /// <item><description>Restarting: Restarting.</description></item>
            /// <item><description>Terminating: Terminating.</description></item>
            /// <item><description>Terminated: Terminated.</description></item>
            /// <item><description>Failed: Failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("livyStatus")]
            [Validation(Required=false)]
            public string LivyStatus { get; set; }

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
            /// <para>The Spark session configuration retrieved from Livy, returned as a JSON object string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;spark.executor.instances&quot;:&quot;2&quot;}</para>
            /// </summary>
            [NameInMap("sparkConfig")]
            [Validation(Required=false)]
            public string SparkConfig { get; set; }

            /// <summary>
            /// <para>The identifier of the Spark session in the associated Livy server. This field may be empty if the session has not been created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("sparkId")]
            [Validation(Required=false)]
            public string SparkId { get; set; }

            /// <summary>
            /// <para>The type of the Spark session retrieved from Livy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pyspark</para>
            /// </summary>
            [NameInMap("sparkKind")]
            [Validation(Required=false)]
            public string SparkKind { get; set; }

            /// <summary>
            /// <para>The running status of the Spark session retrieved from Livy. A value of idle indicates that the session is ready and idle.</para>
            /// 
            /// <b>Example:</b>
            /// <para>idle</para>
            /// </summary>
            [NameInMap("sparkState")]
            [Validation(Required=false)]
            public string SparkState { get; set; }

            /// <summary>
            /// <para>The asynchronous creation status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>pending: The creation is in progress.</description></item>
            /// <item><description>created: The creation is complete.</description></item>
            /// <item><description>failed: The creation failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>created</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The ID of the MaxCompute tenant that submitted the creation request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000000000000000</para>
            /// </summary>
            [NameInMap("tenantId")]
            [Validation(Required=false)]
            public string TenantId { get; set; }

            /// <summary>
            /// <para>The ticket ID of the creation request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3f82546c-fc23-49cb-97b9-001d69cc5218</para>
            /// </summary>
            [NameInMap("ticketId")]
            [Validation(Required=false)]
            public string TicketId { get; set; }

            /// <summary>
            /// <para>The ID of the user that submitted the creation request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000000000000000</para>
            /// </summary>
            [NameInMap("userId")]
            [Validation(Required=false)]
            public string UserId { get; set; }

            /// <summary>
            /// <para>The account type of the user to which the Livy server belongs. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>customer: Alibaba Cloud account.</description></item>
            /// <item><description>sub: RAM user.</description></item>
            /// <item><description>AssumedRoleUser: STS temporary identity.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>customer</para>
            /// </summary>
            [NameInMap("userType")]
            [Validation(Required=false)]
            public string UserType { get; set; }

        }

        /// <summary>
        /// <para>The error code returned if the API request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Bad Request</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned if the API request fails.</para>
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
