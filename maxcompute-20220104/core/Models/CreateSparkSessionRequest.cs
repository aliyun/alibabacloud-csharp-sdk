// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateSparkSessionRequest : TeaModel {
        /// <summary>
        /// <para>The Livy server configuration used to match or create a Livy server. Both keys and values are strings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;livy.server.spark.total.capacity&quot;:&quot;50&quot;}</para>
        /// </summary>
        [NameInMap("livyConfig")]
        [Validation(Required=false)]
        public Dictionary<string, string> LivyConfig { get; set; }

        /// <summary>
        /// <para>The name of the Livy server to reuse. If omitted, the service matches a server from the pool and creates one if necessary.</para>
        /// 
        /// <b>Example:</b>
        /// <para>livy-demo</para>
        /// </summary>
        [NameInMap("livyName")]
        [Validation(Required=false)]
        public string LivyName { get; set; }

        /// <summary>
        /// <para>The name of the MaxCompute project where the Spark session is created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>spark_demo_project</para>
        /// </summary>
        [NameInMap("projectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The name of the MaxCompute compute quota used by the session. If a Livy server is specified, the quota must match the quota of the Livy server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>spark_demo_quota</para>
        /// </summary>
        [NameInMap("quotaNickName")]
        [Validation(Required=false)]
        public string QuotaNickName { get; set; }

        /// <summary>
        /// <para>The Spark session configuration, passed as a Base64-encoded string of a JSON object. The example configures two executors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJzcGFyay5leGVjdXRvci5pbnN0YW5jZXMiOiIyIn0=</para>
        /// </summary>
        [NameInMap("sparkConfig")]
        [Validation(Required=false)]
        public string SparkConfig { get; set; }

    }

}
