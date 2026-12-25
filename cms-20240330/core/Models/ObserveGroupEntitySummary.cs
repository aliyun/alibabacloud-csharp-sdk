// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ObserveGroupEntitySummary : TeaModel {
        /// <summary>
        /// <para>实体分类。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs</para>
        /// </summary>
        [NameInMap("entityCategory")]
        [Validation(Required=false)]
        public string EntityCategory { get; set; }

        /// <summary>
        /// <para>该类型实体总数。</para>
        /// 
        /// <b>Example:</b>
        /// <para>9</para>
        /// </summary>
        [NameInMap("entityCount")]
        [Validation(Required=false)]
        public int? EntityCount { get; set; }

        /// <summary>
        /// <para>实体域。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs</para>
        /// </summary>
        [NameInMap("entityDomain")]
        [Validation(Required=false)]
        public string EntityDomain { get; set; }

        /// <summary>
        /// <para>实体类型。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs.rocketmq.topic</para>
        /// </summary>
        [NameInMap("entityType")]
        [Validation(Required=false)]
        public string EntityType { get; set; }

        /// <summary>
        /// <para>该类型主实体数量。</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("mainCount")]
        [Validation(Required=false)]
        public long? MainCount { get; set; }

        /// <summary>
        /// <para>该类型关联子实体数量。</para>
        /// 
        /// <b>Example:</b>
        /// <para>9</para>
        /// </summary>
        [NameInMap("relatedCount")]
        [Validation(Required=false)]
        public long? RelatedCount { get; set; }

    }

}
