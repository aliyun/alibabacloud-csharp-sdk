// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class AddImageRequest : TeaModel {
        /// <summary>
        /// <para>The JSON request body. The namespace, repository, and version parameters specify the image namespace, repository, and version tag, respectively. For Enterprise Edition images, you must specify imageInstance. You can set vpcId, vSwitchId, and securityGroupId based on your access requirements. The comment parameter is used to add remarks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;namespace&quot;:&quot;example_namespace&quot;,&quot;repository&quot;:&quot;example_python&quot;,&quot;version&quot;:&quot;1.0&quot;,&quot;comment&quot;:&quot;Python data processing environment&quot;}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The name of the image.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_python_image</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
