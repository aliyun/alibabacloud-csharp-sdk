// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class GetVideoAutoFlipJobRequest : TeaModel {
        /// <summary>
        /// <para>Submit 返回的任务 ID，不能为空白或含控制字符。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vaf_4e1aa349c07c417fa307a8d0792ea6ee</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>可选的展示错误语言，例如 zh-CN、en-US；只影响展示文案，不改变错误码或任务状态。</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("YikeLang")]
        [Validation(Required=false)]
        public string YikeLang { get; set; }

    }

}
