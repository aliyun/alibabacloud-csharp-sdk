// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ObserveGroupGoldenMetricInstance : TeaModel {
        /// <summary>
        /// <para>实体标识字段。</para>
        /// </summary>
        [NameInMap("identityField")]
        [Validation(Required=false)]
        public string IdentityField { get; set; }

        /// <summary>
        /// <para>实体键。</para>
        /// </summary>
        [NameInMap("key")]
        [Validation(Required=false)]
        public string Key { get; set; }

        /// <summary>
        /// <para>资源地域。</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>样本值。</para>
        /// </summary>
        [NameInMap("value")]
        [Validation(Required=false)]
        public double? Value { get; set; }

    }

}
