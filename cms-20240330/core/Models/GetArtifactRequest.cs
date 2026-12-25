// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetArtifactRequest : TeaModel {
        /// <summary>
        /// <para>The relative path of the artifact file to download from the root directory of the digital human files, including the file name. Use <c>/</c> to separate multiple directory levels. The path must not start with <c>/</c> or contain <c>..</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>reports/a.txt</para>
        /// </summary>
        [NameInMap("artifactPath")]
        [Validation(Required=false)]
        public string ArtifactPath { get; set; }

    }

}
