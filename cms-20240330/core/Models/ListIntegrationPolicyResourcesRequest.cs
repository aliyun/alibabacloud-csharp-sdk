// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListIntegrationPolicyResourcesRequest : TeaModel {
        /// <summary>
        /// <para>The name of the addon release.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Environment</para>
        /// </summary>
        [NameInMap("kind")]
        [Validation(Required=false)]
        public string Kind { get; set; }

        /// <summary>
        /// <para>The label selector.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;app&quot;:&quot;cms-exporter&quot;}</para>
        /// </summary>
        [NameInMap("labelSelectors")]
        [Validation(Required=false)]
        public Dictionary<string, string> LabelSelectors { get; set; }

        /// <summary>
        /// <para>The name of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>plugin-test-not-delete-default</para>
        /// </summary>
        [NameInMap("namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

    }

}
