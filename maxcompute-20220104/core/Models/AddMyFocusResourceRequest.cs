// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class AddMyFocusResourceRequest : TeaModel {
        /// <summary>
        /// <para>The optional extended information saved with the focus entry. The console saves the region where the resource is located as a JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;regionId&quot;:&quot;cn-hangzhou&quot;}</para>
        /// </summary>
        [NameInMap("resExt")]
        [Validation(Required=false)]
        public string ResExt { get; set; }

        /// <summary>
        /// <para>The name of the resource to focus on. Use the project name for projects and the quota name for quotas.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_project</para>
        /// </summary>
        [NameInMap("resName")]
        [Validation(Required=false)]
        public string ResName { get; set; }

        /// <summary>
        /// <para>The type of the resource to focus on. Use PROJECT for projects.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PROJECT</para>
        /// </summary>
        [NameInMap("resType")]
        [Validation(Required=false)]
        public string ResType { get; set; }

    }

}
