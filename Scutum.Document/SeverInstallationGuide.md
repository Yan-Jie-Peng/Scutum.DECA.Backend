# Scutum

## CentOS 7 服务器 SSH 配置指南
### 开启 SSH 服务
#### 1.安装SSH服务（如果尚未安装）:
##### sudo yum install -y openssh-server
#### 2.启动SSH服务:
##### sudo systemctl start sshd
#### 3.设置SSH服务开机自启:
##### sudo systemctl enable sshd
#### 4.检查SSH服务状态:
##### sudo systemctl status sshd
### 查询 SSH 端口
#### 查看SSH配置文件以查询当前SSH端口:
##### sudo cat /etc/ssh/sshd_config | grep Port
### 如果需要更改 SSH 端口
#### 使用文本编辑器（如 vi）打开SSH配置文件:
##### sudo vi /etc/ssh/sshd_config
#### 查找 #Port 22 这行，去掉注释，并将 22 改为您想要设定的端口号。
#### 保存并关闭文件。
#### 重启SSH服务以应用更改:
##### sudo systemctl restart sshd
#### 如果您的服务器启用了防火墙，请确保新端口已经允许通过:
##### sudo firewall-cmd --permanent --zone=public --add-port=新端口号/tcp
##### sudo firewall-cmd --reload
#### 请注意，更改SSH端口后，您需要在使用SSH客户端连接服务器时指定新端口。
#### 按照以上步骤，您可以在CentOS 7服务器上成功开启、查询及更改SSH端口。更改端口可以增加服务器的安全性，但请确保新设定的端口不与其他服务冲突，并且已在服务器的防火墙中开放。
---
## Centos7 yum安装MySQL8.0
### 一、检查系统中是否有系统自带的mysql服务，如果有的话先卸载自带**
#### 1.查看自带安装的mysql
##### rpm -qa|grep -i mysql
#### 2.查看mysql的运行状态并停止
##### 查看服务状态：service mysqld status
##### 停止服务运行：service mysqld stop (启动命令为：service mysqld start)
#### 3.卸载安装的mysql（安装包服务版本依据自己系统的修改）
##### （1）卸载相关服务
###### rpm -ev mysql-community-client-8.0.32-1.el7.x86_64 --nodeps
###### rpm -ev mysql-community-common-8.0.32-1.el7.x86_64 --nodeps
###### rpm -ev mysql-community-server-8.0.32-1.el7.x86_64 --nodeps
###### rpm -ev mysql-community-libs-8.0.32-1.el7.x86_64 --nodeps
##### （2）查询并删除Mysql相关目录（）
###### 查询：find / -name mysql
###### 删除：rm -rf /var/lib/mysql/
###### rm -rf /usr/lib64/mysql
###### rm -rf /etc/selinux/targeted/active/modules/100/mysql
###### rm -rf /etc/selinux/targeted/tmp/modules/100/mysql
###### 删除my.cnf：rm-rf /etc/my.cnf
###### 删除MySQL的默认密码：rm-rf /root/.mysql_sercret
#### 4.查询并删除mariadb的安装包
###### 查询：rpm -qa | grep mariadb
###### 卸载：rpm -e mariadb-libs-5.5.60-1.el7_5.x86_64 --nodeps
#### 5.检查卸载情况，如果还有继续删除卸载
###### rpm -qa|grep -i mysql
### 二 .安装MySQL并配置
#### 1、配置Mysql 8.0安装源
##### yum localinstall repo.mysql.com//mysql80-community-release-el7-1.noarch.rpm
#### 2、安装MySQL服务
##### （1）yum install mysql-community-server
##### 注意：安装服务如果提示 Failing package is: mysql-community-client-8.0.32-1.el7.x86_64.rpm 的公钥匙尚未安装
##### GPG Keys are configured as: file:///etc/pki/rpm-gpg/RPM-GPG-KEY-mysql这个错误，
##### 执行以下命令重新获取yum install mysql-community-server
#### 3、启动MySql服务
##### （1）systemctl start mysqld（启动服务）
##### （2）systemctl enable mysqld（开启自启）
##### （3）service mysqld status（查看状态）
#### 4、查看默认密码
##### (1)grep 'temporary password' /var/log/mysqld.log
#### 5、登录MySQL重置密码
##### （1）[root@localhost ~]# mysql -uroot -p
##### Enter password:
##### mysql> ALTER USER 'root'@'localhost' IDENTIFIED WITH mysql_native_password BY '123456';
##### ERROR 1819 (HY000): Your password does not satisfy the current policy requirements(提示这个错误是mysql密码初始设置规则为大小写字母+数字+特殊字符)
##### （2）先按照规则设置一个密码：ALTER USER 'root'@'localhost' IDENTIFIED WITH mysql_native_password BY 'Zxc123456!';
#### 6、授权
##### （1）远程登录授权
##### update mysql.user set host='%' where user="root";
##### flush privileges;
##### select user,host from mysql.user;
##### 依次执行
##### （2）用户授权
##### grant all privileges on *.* to 'root'@'%';
##### flush privileges;
##### show grants for root@'%'\G;
##### 这样授权就成功了
#### 6、查看并开启防火墙3306端口
##### 查看：firewall-cmd --query-port=3306/tcp
##### 端口未开放
##### 开启：firewall-cmd --zone=public --add-port=3306/tcp --permanent
##### 重载：firewall-cmd --reload
##### 至此安装完成，查看mysql版本
##### mysql --version
---
## InfluxDB 安装
### 一、yum在线安装InfluxDB
#### 下载包
##### 根据自己需要选择对应版本，下方选择版本为1.7.5
##### wget https://dl.influxdata.com/influxdb/releases/influxdb-1.7.5.x86_64.rpm 
#### 修改配置文件  
##### vim /etc/influxdb/influxdb.conf 
##### reporting-disabled = true ( 这个要设置真，关闭定时上传数据到influxdata.com)
##### #bind-address = ":8086"(这个需要自己手动添加，指定http的连接操作端口，默认为8086) 
##### [admin]
#####   # Determines whether the admin service is enabled.
#####   enabled = true （web管理界面，1.1版本以上默认关闭。需要的话，可以手动打开）
##### The default bind address used by the admin service.
#####   bind-address = ":8083"    （web服务界面的端口）
### 二、设置开机启动
#### 启动influxdb
##### systemctl start influxdb 
#### 设为开机启动
##### systemctl enable influxdb
#### 进入influxdb 
##### influx 
#### 查看并开启防火墙8086端口
##### firewall-cmd --zone=public --add-port=8086/tcp --permanent
##### systemctl restart firewalld.service --启动防火墙
---
## Docker的安装
### 1. 确定Linux版本
#### 新版本的Docker对Linux系统版本有一定的要求。如果Linux的发行版系统是centOS，安装最新版的docker需要centOS 7以上的系统。
#### 打开终端，输入cat /etc/os-release查看系统信息。
#### 确保自己的系统满足安装要求。
### 2.安装Docker
#### step 1: 安装必要的一些系统工具
##### sudo yum install -y yum-utils device-mapper-persistent-data lvm2
#### Step 2: 添加软件源信息
##### sudo yum-config-manager --add-repo http://mirrors.aliyun.com/docker-ce/linux/centos/docker-ce.repo
#### Step 3: 更新yum索引列表并安装Docker引擎
##### sudo yum makecache fast
##### yum索引列表没有更新可以直接使用yum makecache
##### sudo yum install docker-ce
##### 安装过程中会提示确认，输入y以确认。
#### Step 4: 开启Docker服务
##### sudo service docker start
### 3.测试是否安装成功
##### 在Terminal中输入docker version，安装成功会版本提示。
##### 查看并开启防火墙：firewall-cmd --query-port=对应端口号/tcp
##### 容器自启动
###### ocker run -p 10086:10086 --name mysql --restart=always 
##### 已启动容器修改自启动
###### docker update --restart=always [容器id或name] 

---
## Yum方式安装Nginx
### 一、Linux下Yum安装Nginx
#### 1、添加Nginx源
##### 第一种方式: 需要先安装epel-release 因为Nginx并不在官方的yum源中,需要第三方的yum源
###### yum -y install epel-release
###### 更新yum源
###### yum -y update
##### 第二种方式: Nginx官网提供了Centos的源地址，可以如下执行命令添加源
###### rpm -Uvh http://nginx.org/packages/centos/7/noarch/RPMS/nginx-release-centos-7-0.el7.ngx.noarch.rpm
#### 2、 安装Nginx
##### yum install -y nginx
#### 3、验证nginx安装是否成功
##### 查看nginx安装版本，-V可以看到nginx的安装的文件路径
##### nginx -V 
##### 查看安装的nginx的版本
##### rpm -qa | grep nginx
#### 4、Nginx启动、设置开机自启、查看运行状态、停止命令
##### systemctl start nginx
##### systemctl enable nginx
##### systemctl status nginx
##### systemctl stop nginx
#### 5、相关文件路径
##### ①配置文件路径
##### 编辑Nginx配置文件
###### vi /etc/nginx/nginx.conf
##### 检测配置文件语法是否正确
###### nginx -t
##### 重新加载Nginx配置
###### nginx -s reload
##### ②日志路径
###### /var/log/nginx
#### 配置nginx需要再默认目录下/etc/nginx/conf.d新增一个scutum.conf内容如下

##### server {
#####	listen 10087;
#####	#listen [::]:80;
#####	server_name 192.168.1.80:10087;
#####	root /usr/www/10087web;
#####	location / {
#####		index index.html;		
#####		try_files $uri $uri/ @router;
#####	}
#####	
#####	location @router{
#####		rewrite ^.*$/index.html last;
#####	}
##### }
##### server {
#####	listen 10088;
#####	#listen [::]:80;
#####	server_name 192.168.1.80:10088;
#####	root /usr/www/10088h5;
#####	location / {
#####		index index.html;		
#####		try_files $uri $uri/ @router;
#####	}
#####	location @router{
#####		rewrite ^.*$/index.html last;
#####	}
##### }

## 在CentOS 7下防火墙操作有以下几种：
1. 关闭防火墙：
- systemctl stop firewalld.service
2. 开启防火墙：
- systemctl start firewalld.service
3. 重启防火墙
- systemctl restart firewalld.service
4. 关闭开机启动：
- systemctl disable firewalld.service
5. 开启开机启动：
- systemctl enable firewalld.service

 
