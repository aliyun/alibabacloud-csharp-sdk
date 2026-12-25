// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ObserveGroupRelatedEntityType : TeaModel {
        /// <summary>
        /// <para>实体中文名称。</para>
        /// 
        /// <b>Example:</b>
        /// <para>RocketMQ Topic</para>
        /// </summary>
        [NameInMap("cnName")]
        [Validation(Required=false)]
        public string CnName { get; set; }

        /// <summary>
        /// <para>关联方向，当前固定为 outgoing，表示沿主实体的直接出边查找关联实体。</para>
        /// 
        /// <b>Example:</b>
        /// <para>outgoing</para>
        /// </summary>
        [NameInMap("direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>实体域。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs</para>
        /// </summary>
        [NameInMap("domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>实体英文名称。</para>
        /// 
        /// <b>Example:</b>
        /// <para>RocketMQ Topic</para>
        /// </summary>
        [NameInMap("enName")]
        [Validation(Required=false)]
        public string EnName { get; set; }

        /// <summary>
        /// <para>实体所属 CommonSchema group。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs-rocketmq</para>
        /// </summary>
        [NameInMap("entityGroup")]
        [Validation(Required=false)]
        public string EntityGroup { get; set; }

        /// <summary>
        /// <para>直接出边关系，use / run_on / calls / contains。</para>
        /// 
        /// <b>Example:</b>
        /// <para>contains</para>
        /// </summary>
        [NameInMap("relation")]
        [Validation(Required=false)]
        public string Relation { get; set; }

        /// <summary>
        /// <para>关联实体类型。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs.rocketmq.topic</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>生效 CommonSchema 版本。</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.1.14</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
