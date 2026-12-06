// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class RemoveMyFocusResourceRequest : TeaModel {
        /// <summary>
        /// <para>The name of the project or quota to unwatch.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_project</para>
        /// </summary>
        [NameInMap("resName")]
        [Validation(Required=false)]
        public string ResName { get; set; }

        /// <summary>
        /// <para>The type of the resource to unwatch. Use PROJECT for projects.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PROJECT</para>
        /// </summary>
        [NameInMap("resType")]
        [Validation(Required=false)]
        public string ResType { get; set; }

    }

}
