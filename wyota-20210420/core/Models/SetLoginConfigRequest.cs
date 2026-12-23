// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class SetLoginConfigRequest : TeaModel {
        /// <summary>
        /// <para>控制纳管软终端在登录流程中是否隐藏组织 ID 页面。取值：true（隐藏）、false（不隐藏，默认）。不传时保留分组原有配置。</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("HideOrgIdPage")]
        [Validation(Required=false)]
        public bool? HideOrgIdPage { get; set; }

        /// <summary>
        /// <para>The main business type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enterprise</para>
        /// </summary>
        [NameInMap("MainBizType")]
        [Validation(Required=false)]
        public string MainBizType { get; set; }

        /// <summary>
        /// <para>The ID of the office network used to configure passwordless logon.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou+dir-363353****</para>
        /// </summary>
        [NameInMap("OfficeSiteId")]
        [Validation(Required=false)]
        public string OfficeSiteId { get; set; }

        /// <summary>
        /// <para>The ID of the terminal group for which to configure passwordless logon.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tg-example</para>
        /// </summary>
        [NameInMap("TerminalGroupId")]
        [Validation(Required=false)]
        public string TerminalGroupId { get; set; }

    }

}
