// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetEntityPortraitGraphRequest : TeaModel {
        /// <summary>
        /// <para>Returns only facts within a single cognitive dimension. Valid values: user_input, infrastructure, compute, workload, delivery, dependency, security, resilience, and observability.</para>
        /// 
        /// <b>Example:</b>
        /// <para>infrastructure</para>
        /// </summary>
        [NameInMap("dimension")]
        [Validation(Required=false)]
        public string Dimension { get; set; }

        /// <summary>
        /// <para>The fact type. Valid values: world, experience, and observation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>world</para>
        /// </summary>
        [NameInMap("factType")]
        [Validation(Required=false)]
        public string FactType { get; set; }

        /// <summary>
        /// <para>The maximum number of fact nodes to return. Default value: 1000. Maximum value: 1000. Edges exist only between the returned nodes. Pagination by using offset is not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("limit")]
        [Validation(Required=false)]
        public int? Limit { get; set; }

        /// <summary>
        /// <para>Filters the results by fact text.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Node pool</para>
        /// </summary>
        [NameInMap("q")]
        [Validation(Required=false)]
        public string Q { get; set; }

    }

}
