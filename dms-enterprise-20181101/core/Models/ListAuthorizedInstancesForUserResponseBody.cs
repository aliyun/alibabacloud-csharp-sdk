// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ListAuthorizedInstancesForUserResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of instances that the user has permissions to access.</para>
        /// </summary>
        [NameInMap("Instances")]
        [Validation(Required=false)]
        public List<ListAuthorizedInstancesForUserResponseBodyInstances> Instances { get; set; }
        public class ListAuthorizedInstancesForUserResponseBodyInstances : TeaModel {
            /// <summary>
            /// <para>The database type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MySQL</para>
            /// </summary>
            [NameInMap("DbType")]
            [Validation(Required=false)]
            public string DbType { get; set; }

            /// <summary>
            /// <para>The environment type of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>product</para>
            /// </summary>
            [NameInMap("EnvType")]
            [Validation(Required=false)]
            public string EnvType { get; set; }

            /// <summary>
            /// <para>The endpoint of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rm-2zex9lrc0gz0****.mysql.rds.aliyuncs.com</para>
            /// </summary>
            [NameInMap("Host")]
            [Validation(Required=false)]
            public string Host { get; set; }

            /// <summary>
            /// <para>The alias of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DMS_TEST</para>
            /// </summary>
            [NameInMap("InstanceAlias")]
            [Validation(Required=false)]
            public string InstanceAlias { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>21****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The permission details. The format of the permission details varies based on the permission source. The following example shows the permission details when the permission source is a regular permission.</para>
            /// </summary>
            [NameInMap("PermissionDetail")]
            [Validation(Required=false)]
            public ListAuthorizedInstancesForUserResponseBodyInstancesPermissionDetail PermissionDetail { get; set; }
            public class ListAuthorizedInstancesForUserResponseBodyInstancesPermissionDetail : TeaModel {
                /// <summary>
                /// <para>The object type of the operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DATABASE</para>
                /// </summary>
                [NameInMap("DsType")]
                [Validation(Required=false)]
                public string DsType { get; set; }

                /// <summary>
                /// <para>The expiration time of the permission.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2024-12-06 10:00:00</para>
                /// </summary>
                [NameInMap("ExpireDate")]
                [Validation(Required=false)]
                public string ExpireDate { get; set; }

                /// <summary>
                /// <para>If the permission source is a access policy, this field includes the name of the access policy and the operations that the user is allowed to perform.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Access policy approved. Policy name: INSTANCE_OWNER. Allowed operations: instance:InstanceQuery</para>
                /// </summary>
                [NameInMap("Message")]
                [Validation(Required=false)]
                public string Message { get; set; }

                /// <summary>
                /// <para>The permission type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>QUERY</b>: Query.</description></item>
                /// <item><description><b>EXPORT</b>: Export.</description></item>
                /// <item><description><b>CORRECT</b>: Change.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>CORRECT</para>
                /// </summary>
                [NameInMap("PermType")]
                [Validation(Required=false)]
                public string PermType { get; set; }

            }

            /// <summary>
            /// <para>The connection port of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3306</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public string Port { get; set; }

            /// <summary>
            /// <para>The user ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>51****</para>
            /// </summary>
            [NameInMap("UserId")]
            [Validation(Required=false)]
            public string UserId { get; set; }

            /// <summary>
            /// <para>The username.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user_test</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

        }

        /// <summary>
        /// <para>The request ID. You can use the request ID to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B7DB89CC-017D-5503-8953-38FFE241A618</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
