// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddosbgp20180720.Models
{
    public class AddRdMemberListRequest : TeaModel {
        /// <summary>
        /// <para>The list of member accounts.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("MemberList")]
        [Validation(Required=false)]
        public List<AddRdMemberListRequestMemberList> MemberList { get; set; }
        public class AddRdMemberListRequestMemberList : TeaModel {
            /// <summary>
            /// <para>The ID of the member account. The account must have been added to the member tree of the current resource directory. You can call the ListAccounts API of Resource Manager to query the Uids of available member accounts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>19510843762****</para>
            /// </summary>
            [NameInMap("Uid")]
            [Validation(Required=false)]
            public string Uid { get; set; }

        }

    }

}
