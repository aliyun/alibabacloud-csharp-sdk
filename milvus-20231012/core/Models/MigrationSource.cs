// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Milvus20231012.Models
{
    public class MigrationSource : TeaModel {
        /// <summary>
        /// <para>The authentication information of the migration source.</para>
        /// </summary>
        [NameInMap("authInfo")]
        [Validation(Required=false)]
        public MigrationSourceAuthInfo AuthInfo { get; set; }
        public class MigrationSourceAuthInfo : TeaModel {
            /// <summary>
            /// <para>The authentication type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TOKEN</para>
            /// </summary>
            [NameInMap("authType")]
            [Validation(Required=false)]
            public string AuthType { get; set; }

            /// <summary>
            /// <para>The password used for authentication.</para>
            /// 
            /// <b>Example:</b>
            /// <para>YourPassword123</para>
            /// </summary>
            [NameInMap("password")]
            [Validation(Required=false)]
            public string Password { get; set; }

            /// <summary>
            /// <para>The token used for authentication.</para>
            /// 
            /// <b>Example:</b>
            /// <para>root:YourPassword123</para>
            /// </summary>
            [NameInMap("token")]
            [Validation(Required=false)]
            public string Token { get; set; }

            /// <summary>
            /// <para>The username used for authentication.</para>
            /// 
            /// <b>Example:</b>
            /// <para>root</para>
            /// </summary>
            [NameInMap("username")]
            [Validation(Required=false)]
            public string Username { get; set; }

        }

        /// <summary>
        /// <para>The name of the database to be migrated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_db</para>
        /// </summary>
        [NameInMap("database")]
        [Validation(Required=false)]
        public string Database { get; set; }

        /// <summary>
        /// <para>The endpoint information of the migration source.</para>
        /// </summary>
        [NameInMap("endpoint")]
        [Validation(Required=false)]
        public MigrationSourceEndpoint Endpoint { get; set; }
        public class MigrationSourceEndpoint : TeaModel {
            /// <summary>
            /// <para>The endpoint of the migration source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c-example-internal.milvus.aliyuncs.com</para>
            /// </summary>
            [NameInMap("endpoint")]
            [Validation(Required=false)]
            public string Endpoint { get; set; }

            /// <summary>
            /// <para>The port number of the migration source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>19530</para>
            /// </summary>
            [NameInMap("port")]
            [Validation(Required=false)]
            public string Port { get; set; }

        }

    }

}
