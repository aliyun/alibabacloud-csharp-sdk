// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class CreateYikeUserRequest : TeaModel {
        /// <summary>
        /// <para>The nickname of the sub-user.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nick</para>
        /// </summary>
        [NameInMap("Nickname")]
        [Validation(Required=false)]
        public string Nickname { get; set; }

        /// <summary>
        /// <para>The password of the sub-user.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>12e8864746a0a398</b></b></para>
        /// </summary>
        [NameInMap("Password")]
        [Validation(Required=false)]
        public string Password { get; set; }

        /// <summary>
        /// <para>The associated projects. Separate multiple project IDs with commas.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>A single user can be added to multiple projects.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>id1,id2</para>
        /// </summary>
        [NameInMap("ProductionIds")]
        [Validation(Required=false)]
        public string ProductionIds { get; set; }

        /// <summary>
        /// <para>The username prefix of the sub-user. Rules:</para>
        /// <list type="bullet">
        /// <item><description>The prefix can be up to 50 characters in length and must be unique within the workspace.</description></item>
        /// <item><description>The system automatically generates a logon name for the user in the following format: {UserNamePrefix}.{WorkspaceCode}@{AlibabaCloudUID}.yikeai.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:test.xxx@xxx.yikeai">test.xxx@xxx.yikeai</a></para>
        /// </summary>
        [NameInMap("UserNamePrefix")]
        [Validation(Required=false)]
        public string UserNamePrefix { get; set; }

        /// <summary>
        /// <para>The workspace ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>llm-az2gglkjauwnnhpq</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
