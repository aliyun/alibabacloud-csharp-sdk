// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mhub20170825.Models
{
    public class CreateProductRequest : TeaModel {
        /// <summary>
        /// <para>Briefly describes the purpose of the project.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAA</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Sets the name of the project. The name must be 1 to 30 characters in length and can contain Chinese characters, uppercase and lowercase English letters, digits, and underscores (_).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>My project name</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
