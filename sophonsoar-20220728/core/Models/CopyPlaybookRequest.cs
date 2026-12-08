// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sophonsoar20220728.Models
{
    public class CopyPlaybookRequest : TeaModel {
        /// <summary>
        /// <para>The description of the playbook.</para>
        /// 
        /// <b>Example:</b>
        /// <para>playbook description</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name of the playbook.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>playbook_xxx</para>
        /// </summary>
        [NameInMap("DisplayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The language type for the request and response messages. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>zh</b> (default): Chinese.</para>
        /// </description></item>
        /// <item><description><para><b>en</b>: English.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The release version of the playbook to copy. Default value: 0. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>-1: the version currently being edited.</para>
        /// </description></item>
        /// <item><description><para>0: the latest published version of the playbook.
        /// When SourcePlaybookUuid points to a preset-type playbook (which you can verify by checking the OwnType field returned by DescribePlaybooks), use ReleaseVersion=0. Preset playbooks do not have editable draft versions. Setting ReleaseVersion=-1 causes the request to fail.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("ReleaseVersion")]
        [Validation(Required=false)]
        public string ReleaseVersion { get; set; }

        /// <summary>
        /// <para>The user ID of the member to which the administrator switches the view.</para>
        /// 
        /// <b>Example:</b>
        /// <para>137602*****718726</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

        /// <summary>
        /// <para>The view type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>0</b> (default): the current account view.</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: the global account view.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("RoleType")]
        [Validation(Required=false)]
        public string RoleType { get; set; }

        /// <summary>
        /// <para>The UUID of the playbook to copy.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/3000306.html">DescribePlaybooks</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>94bc318c-<b><b>-4cba-</b></b>-801ccb0d739f</para>
        /// </summary>
        [NameInMap("SourcePlaybookUuid")]
        [Validation(Required=false)]
        public string SourcePlaybookUuid { get; set; }

    }

}
