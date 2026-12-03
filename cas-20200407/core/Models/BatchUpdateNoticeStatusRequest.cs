// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class BatchUpdateNoticeStatusRequest : TeaModel {
        /// <summary>
        /// <para>The list of primary key identifiers to be synchronized to Certificate Service. Separate multiple IDs with commas (,).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>888</para>
        /// </summary>
        [NameInMap("Ids")]
        [Validation(Required=false)]
        public string Ids { get; set; }

        /// <summary>
        /// <para>Specifies the language of the request and response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The business code for message notifications. The value is fixed to ssl.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ssl</para>
        /// </summary>
        [NameInMap("NoticeBiz")]
        [Validation(Required=false)]
        public string NoticeBiz { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable message notifications. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>--enable: Enabled.</description></item>
        /// <item><description>--disable: Disabled.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>disable</para>
        /// </summary>
        [NameInMap("NoticeStatus")]
        [Validation(Required=false)]
        public string NoticeStatus { get; set; }

        /// <summary>
        /// <para>Specifies the source IP address of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>47.98.242.200</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

    }

}
