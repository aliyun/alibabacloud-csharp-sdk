// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ObserveGroupPromInstance : TeaModel {
        /// <summary>
        /// <para>Prometheus 实例 ID，如 rw-xxxxxxxxxx。</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>实例来源：system 表示系统根据 workspace/UModel 自动识别，custom 表示用户在控制台手动选择。</para>
        /// </summary>
        [NameInMap("kind")]
        [Validation(Required=false)]
        public string Kind { get; set; }

        /// <summary>
        /// <para>Prometheus 实例所在地域。为空时后端按观测分组所属 workspace 地域补齐。</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>记录写入或选择时间，格式 yyyy-MM-dd HH:mm:ss。</para>
        /// </summary>
        [NameInMap("time")]
        [Validation(Required=false)]
        public string Time { get; set; }

    }

}
