// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateLivyServerRequest : TeaModel {
        /// <summary>
        /// <para>The runtime configuration of the Livy server. Both keys and values are strings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;livy.server.spark.total.capacity&quot;:&quot;50&quot;}</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, string> Config { get; set; }

        /// <summary>
        /// <para>The name of the Livy server. The name must be unique within the same user and can contain letters, digits, underscores (_), and hyphens (-).</para>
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
        /// <para>The name of the MaxCompute compute quota used by the Livy server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>spark_demo_quota</para>
        /// </summary>
        [NameInMap("quotaNickName")]
        [Validation(Required=false)]
        public string QuotaNickName { get; set; }

    }

}
